using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KotoFlow.Core.Models;

namespace KotoFlow.Core.Engines;

public enum DiffKind
{
    Unchanged,
    Removed,
    Added
}

public sealed record DiffSegment(string Text, DiffKind Kind);

public sealed record GrammarIssue(
    string OriginalFragment,
    string SuggestedFragment,
    string ReasonZh,
    string Category
);

public sealed record GrammarCheckResult(
    string OriginalText,
    string CorrectedText,
    IReadOnlyList<GrammarIssue> Issues,
    IReadOnlyList<DiffSegment> DiffSegments,
    string PoliteVersion,
    string CasualVersion,
    string BusinessVersion,
    bool UsedLocalAi
);

/// <summary>
/// Pure offline, zero-GPU Japanese grammar checker & tone rewriter.
/// Detects particle misuse, conjugation errors, double honorifics, and Chinese-style literal phrasing.
/// </summary>
public sealed class OfflineGrammarChecker
{
    private sealed record GrammarRule(
        Regex Pattern,
        string Replacement,
        string ReasonZh,
        string Category
    );

    private static readonly List<GrammarRule> Rules = new()
    {
        // Conjugation errors
        new(new Regex(@"行(く|き)ます", RegexOptions.Compiled), "行きます", "五段动词「行く」的ます形应为「行きます」", "动词变形"),
        new(new Regex(@"食べ(る)ます", RegexOptions.Compiled), "食べます", "一段动词「食べる」接「ます」需去掉「る」", "动词变形"),
        new(new Regex(@"見(る)ます", RegexOptions.Compiled), "見ます", "一段动词「見る」接「ます」需去掉「る」", "动词变形"),
        new(new Regex(@"するます", RegexOptions.Compiled), "します", "サ变动词「する」的ます形应为「します」", "动词变形"),
        new(new Regex(@"来るます|くるます", RegexOptions.Compiled), "来ます", "カ变动词「来る」的ます形应为「来ます（きます）」", "动词变形"),
        new(new Regex(@"行きて", RegexOptions.Compiled), "行って", "「行く」的て形为特殊促音便「行って」", "て形误用"),
        new(new Regex(@"書きて", RegexOptions.Compiled), "書いて", "く结尾五段动词て形应发生イ音便：「書いて」", "て形误用"),
        new(new Regex(@"読みて", RegexOptions.Compiled), "読んで", "む结尾五段动词て形应发生拨音便：「読んで」", "て形误用"),
        new(new Regex(@"飲みて", RegexOptions.Compiled), "飲んで", "む结尾五段动词て形应发生拨音便：「飲んで」", "て形误用"),

        // Redundant です after ます / verb
        new(new Regex(@"ますです", RegexOptions.Compiled), "ます", "「ます」本身已是敬体，后面不能再加「です」", "敬体冗余"),
        new(new Regex(@"ましたです", RegexOptions.Compiled), "ました", "「ました」本身已是过去敬体，无需再加「です」", "敬体冗余"),
        new(new Regex(@"ませんです", RegexOptions.Compiled), "ません", "「ません」后不接「です」（否定过去可用「ませんでした」）", "敬体冗余"),

        // Particle misuse
        new(new Regex(@"(学校|会社|日本|東京|家)を(行きます|行く|行った|行きました)", RegexOptions.Compiled),
            "$1へ$2", "表示移动目的地应使用助词「へ」或「に」，而非「を」", "助词误用"),
        new(new Regex(@"(日本語|英語|中国語|料理|歌)を(好き|上手|下手|わかる|わかります|できます)", RegexOptions.Compiled),
            "$1が$2", "表示好恶、能力或理解的对象时，助词应使用「が」而非「を」", "助词误用"),
        new(new Regex(@"(友達|先生|彼|彼女)を(会います|会う|会った|会いました)", RegexOptions.Compiled),
            "$1に$2", "动词「会う（见面）」的对象应使用助词「に」或「と」", "助词误用"),
        new(new Regex(@"(部屋|家|図書館|カフェ)に(勉強|仕事|食事)(します|する|しました)", RegexOptions.Compiled),
            "$1で$2$3", "表示动作进行的场所应使用助词「で」，而非「に」", "助词误用"),
        new(new Regex(@"私は(.+?)を好き", RegexOptions.Compiled),
            "私は$1が好き", "「好き」的对象应使用助词「が」", "助词误用"),

        // Double honorifics
        new(new Regex(@"おっしゃられる", RegexOptions.Compiled), "おっしゃる", "「おっしゃる」本身已是尊敬语，加上「られる」属于二重敬语", "敬语误用"),
        new(new Regex(@"ご覧になられる", RegexOptions.Compiled), "ご覧になる", "「ご覧になる」本身已是尊敬语，无需再加「られる」", "敬语误用"),
        new(new Regex(@"お(待|確認|願)いいたします", RegexOptions.Compiled), "お$1いいたします", "提示：规范谦让语表达", "敬语"),

        // Chinese-style literal phrasing & punctuation
        new(new Regex(@"あなたをありがとう(ございます)?", RegexOptions.Compiled),
            "ありがとうございます", "日语表达感谢不直译「あなたを」，直接说「ありがとうございます」更自然", "中式日语"),
        new(new Regex(@"，", RegexOptions.Compiled), "、", "日文顿号/逗号应使用「、」", "标点规范")
    };

    public GrammarCheckResult Check(string inputText, JapaneseTone preferredTone = JapaneseTone.Polite)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            return new GrammarCheckResult(
                inputText, inputText, Array.Empty<GrammarIssue>(),
                Array.Empty<DiffSegment>(), inputText, inputText, inputText, false);
        }

        var current = inputText;
        var issues = new List<GrammarIssue>();

        foreach (var rule in Rules)
        {
            if (rule.Category == "敬语")
            {
                continue;
            }

            var match = rule.Pattern.Match(current);
            if (!match.Success)
            {
                continue;
            }

            var updated = rule.Pattern.Replace(current, rule.Replacement);
            if (!string.Equals(updated, current, StringComparison.Ordinal))
            {
                var replacedFragment = rule.Pattern.Replace(match.Value, rule.Replacement);
                issues.Add(new GrammarIssue(match.Value, replacedFragment, rule.ReasonZh, rule.Category));
                current = updated;
            }
        }

        var polite = ConvertTone(current, JapaneseTone.Polite);
        var casual = ConvertTone(current, JapaneseTone.Casual);
        var business = ConvertTone(current, JapaneseTone.Business);

        var finalCorrected = preferredTone switch
        {
            JapaneseTone.Casual => casual,
            JapaneseTone.Business => business,
            _ => current
        };

        var diff = BuildDiff(inputText, finalCorrected);

        return new GrammarCheckResult(
            OriginalText: inputText,
            CorrectedText: finalCorrected,
            Issues: issues,
            DiffSegments: diff,
            PoliteVersion: polite,
            CasualVersion: casual,
            BusinessVersion: business,
            UsedLocalAi: false);
    }

    public static string ConvertTone(string text, JapaneseTone targetTone)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        return targetTone switch
        {
            JapaneseTone.Casual => text
                .Replace("ありがとうございます", "ありがとう")
                .Replace("すみません", "ごめん")
                .Replace("よろしいですか", "いい？")
                .Replace("お願いします", "お願い")
                .Replace("わかりました", "わかった")
                .Replace("行きます", "行く")
                .Replace("食べます", "食べる")
                .Replace("します", "する")
                .Replace("です。", "だよ。")
                .Replace("です", "だ"),

            JapaneseTone.Business => text
                .Replace("ありがとうございます", "誠にありがとうございます")
                .Replace("すみません", "申し訳ございません")
                .Replace("お願いします", "よろしくお願いいたします")
                .Replace("わかりました", "承知いたしました")
                .Replace("確認します", "ご確認いたします")
                .Replace("修正しました", "修正いたしました")
                .Replace("私", "わたくし"),

            _ => text
                .Replace("ありがとう。", "ありがとうございます。")
                .Replace("ごめん。", "すみません。")
                .Replace("わかった", "わかりました")
                .Replace("行く。", "行きます。")
                .Replace("食べる。", "食べます。")
        };
    }

    public static IReadOnlyList<DiffSegment> BuildDiff(string original, string corrected)
    {
        if (string.Equals(original, corrected, StringComparison.Ordinal))
        {
            return new[] { new DiffSegment(original, DiffKind.Unchanged) };
        }

        // Longest common prefix & suffix for crisp inline word/char diff
        var prefixLen = 0;
        var minLen = Math.Min(original.Length, corrected.Length);
        while (prefixLen < minLen && original[prefixLen] == corrected[prefixLen])
        {
            prefixLen++;
        }

        var suffixLen = 0;
        while (suffixLen < minLen - prefixLen &&
               original[original.Length - 1 - suffixLen] == corrected[corrected.Length - 1 - suffixLen])
        {
            suffixLen++;
        }

        var segments = new List<DiffSegment>();
        if (prefixLen > 0)
        {
            segments.Add(new DiffSegment(original[..prefixLen], DiffKind.Unchanged));
        }

        var removedLen = original.Length - prefixLen - suffixLen;
        if (removedLen > 0)
        {
            segments.Add(new DiffSegment(original.Substring(prefixLen, removedLen), DiffKind.Removed));
        }

        var addedLen = corrected.Length - prefixLen - suffixLen;
        if (addedLen > 0)
        {
            segments.Add(new DiffSegment(corrected.Substring(prefixLen, addedLen), DiffKind.Added));
        }

        if (suffixLen > 0)
        {
            segments.Add(new DiffSegment(original[^suffixLen..], DiffKind.Unchanged));
        }

        return segments;
    }
}
