using System.Collections.Generic;
using System.Text;

namespace KotoFlow.Core.Engines;

/// <summary>
/// Converts Romaji to Hiragana / Katakana and provides common Kanji candidates.
/// </summary>
public static class RomajiConverter
{
    private static readonly Dictionary<string, string> RomajiTable = new()
    {
        // Vowels
        ["a"] = "あ", ["i"] = "い", ["u"] = "う", ["e"] = "え", ["o"] = "お",
        // K
        ["ka"] = "か", ["ki"] = "き", ["ku"] = "く", ["ke"] = "け", ["ko"] = "こ",
        ["kya"] = "きゃ", ["kyu"] = "きゅ", ["kyo"] = "きょ",
        // G
        ["ga"] = "が", ["gi"] = "ぎ", ["gu"] = "ぐ", ["ge"] = "げ", ["go"] = "ご",
        ["gya"] = "ぎゃ", ["gyu"] = "ぎゅ", ["gyo"] = "ぎょ",
        // S
        ["sa"] = "さ", ["si"] = "し", ["shi"] = "し", ["su"] = "す", ["se"] = "せ", ["so"] = "そ",
        ["sha"] = "しゃ", ["shu"] = "しゅ", ["sho"] = "しょ",
        ["sya"] = "しゃ", ["syu"] = "しゅ", ["syo"] = "しょ",
        // Z / J
        ["za"] = "ざ", ["zi"] = "じ", ["ji"] = "じ", ["zu"] = "ず", ["ze"] = "ぜ", ["zo"] = "ぞ",
        ["ja"] = "じゃ", ["ju"] = "じゅ", ["jo"] = "じょ",
        ["jya"] = "じゃ", ["jyu"] = "じゅ", ["jyo"] = "じょ",
        // T
        ["ta"] = "た", ["ti"] = "ち", ["chi"] = "ち", ["tu"] = "つ", ["tsu"] = "つ", ["te"] = "て", ["to"] = "と",
        ["cha"] = "ちゃ", ["chu"] = "ちゅ", ["cho"] = "ちょ",
        ["tya"] = "ちゃ", ["tyu"] = "ちゅ", ["tyo"] = "ちょ",
        // D
        ["da"] = "だ", ["di"] = "ぢ", ["du"] = "づ", ["de"] = "で", ["do"] = "ど",
        // N
        ["na"] = "な", ["ni"] = "に", ["nu"] = "ぬ", ["ne"] = "ね", ["no"] = "の",
        ["nya"] = "にゃ", ["nyu"] = "にゅ", ["nyo"] = "にょ",
        ["n'"] = "ん",
        // H / F
        ["ha"] = "は", ["hi"] = "ひ", ["hu"] = "ふ", ["fu"] = "ふ", ["he"] = "へ", ["ho"] = "ほ",
        ["hya"] = "ひゃ", ["hyu"] = "ひゅ", ["hyo"] = "ひょ",
        // B / P
        ["ba"] = "ば", ["bi"] = "び", ["bu"] = "ぶ", ["be"] = "べ", ["bo"] = "ぼ",
        ["bya"] = "びゃ", ["byu"] = "びゅ", ["byo"] = "びょ",
        ["pa"] = "ぱ", ["pi"] = "ぴ", ["pu"] = "ぷ", ["pe"] = "ぺ", ["po"] = "ぽ",
        ["pya"] = "ぴゃ", ["pyu"] = "ぴゅ", ["pyo"] = "ぴょ",
        // M
        ["ma"] = "ま", ["mi"] = "み", ["mu"] = "む", ["me"] = "め", ["mo"] = "も",
        ["mya"] = "みゃ", ["myu"] = "みゅ", ["myo"] = "みょ",
        // Y
        ["ya"] = "や", ["yu"] = "ゆ", ["yo"] = "よ",
        // R
        ["ra"] = "ら", ["ri"] = "り", ["ru"] = "る", ["re"] = "れ", ["ro"] = "ろ",
        ["rya"] = "りゃ", ["ryu"] = "りゅ", ["ryo"] = "りょ",
        // W
        ["wa"] = "わ", ["wo"] = "を",
        // Punctuation
        ["-"] = "ー"
    };

    private static readonly Dictionary<string, (string Kanji, string Meaning)[]> KanaKanjiDict = new()
    {
        ["こんにちは"] = new[] { ("今日は", "你好") },
        ["ありがとう"] = new[] { ("有難う", "谢谢") },
        ["ありがとうございます"] = new[] { ("有難うございます", "非常感谢") },
        ["すみません"] = new[] { ("済みません", "对不起 / 不好意思") },
        ["おはよう"] = new[] { ("お早う", "早安") },
        ["おはようございます"] = new[] { ("お早うございます", "早上好") },
        ["にほんご"] = new[] { ("日本語", "日语") },
        ["にほん"] = new[] { ("日本", "日本") },
        ["きょう"] = new[] { ("今日", "今天") },
        ["あした"] = new[] { ("明日", "明天") },
        ["きのう"] = new[] { ("昨日", "昨天") },
        ["てんき"] = new[] { ("天気", "天气") },
        ["しごと"] = new[] { ("仕事", "工作") },
        ["かいぎ"] = new[] { ("会議", "会议") },
        ["かくにん"] = new[] { ("確認", "确认") },
        ["しゅうせい"] = new[] { ("修正", "修改") },
        ["もんだい"] = new[] { ("問題", "问题") },
        ["だいじょうぶ"] = new[] { ("大丈夫", "没关系 / 可以") },
        ["おねがいします"] = new[] { ("お願いします", "拜托了 / 请") },
        ["おつかれさまです"] = new[] { ("お疲れ様です", "辛苦了") },
        ["わたし"] = new[] { ("私", "我") },
        ["ともだち"] = new[] { ("友達", "朋友") },
        ["がっこう"] = new[] { ("学校", "学校") },
        ["かいしゃ"] = new[] { ("会社", "公司") },
        ["でんしゃ"] = new[] { ("電車", "电车") },
        ["たべる"] = new[] { ("食べる", "吃") },
        ["のむ"] = new[] { ("飲む", "喝") },
        ["いく"] = new[] { ("行く", "去") },
        ["くる"] = new[] { ("来る", "来") },
        ["みる"] = new[] { ("見る", "看") },
        ["かく"] = new[] { ("書く", "写") }
    };

    public static string ToHiragana(string romaji)
    {
        if (string.IsNullOrEmpty(romaji))
        {
            return string.Empty;
        }

        var lower = romaji.ToLowerInvariant();
        var sb = new StringBuilder();
        var i = 0;

        while (i < lower.Length)
        {
            // Double consonant -> sokuon (っ); for 'nn', emit 'ん' only when not followed by a vowel/y (or consume both at end)
            if (lower[i] == 'n' && i + 1 < lower.Length && lower[i + 1] == 'n')
            {
                sb.Append('ん');
                if (i + 2 < lower.Length && (IsVowel(lower[i + 2]) || lower[i + 2] == 'y'))
                {
                    i += 1; // Keep second 'n' for na/ni/nu/ne/no/nya...
                }
                else
                {
                    i += 2;
                }
                continue;
            }

            if (i + 1 < lower.Length &&
                lower[i] == lower[i + 1] &&
                IsConsonant(lower[i]) &&
                lower[i] != 'n')
            {
                sb.Append('っ');
                i++;
                continue;
            }

            // Try 3-char, 2-char, 1-char match
            var matched = false;
            for (var len = 3; len >= 1; len--)
            {
                if (i + len > lower.Length)
                {
                    continue;
                }

                var sub = lower.Substring(i, len);
                if (RomajiTable.TryGetValue(sub, out var kana))
                {
                    sb.Append(kana);
                    i += len;
                    matched = true;
                    break;
                }
            }

            if (matched)
            {
                continue;
            }

            // Standalone 'n' before consonant or end
            if (lower[i] == 'n' && (i == lower.Length - 1 || (!IsVowel(lower[i + 1]) && lower[i + 1] != 'y')))
            {
                sb.Append('ん');
                i++;
                continue;
            }

            sb.Append(lower[i]);
            i++;
        }

        return sb.ToString();
    }

    public static string ToKatakana(string hiragana)
    {
        var sb = new StringBuilder(hiragana.Length);
        foreach (var ch in hiragana)
        {
            if (ch >= '\u3041' && ch <= '\u3096')
            {
                sb.Append((char)(ch + 0x60));
            }
            else
            {
                sb.Append(ch);
            }
        }
        return sb.ToString();
    }

    public static IReadOnlyList<(string Kanji, string Meaning)> LookupKanji(string hiragana)
    {
        return KanaKanjiDict.TryGetValue(hiragana, out var items)
            ? items
            : System.Array.Empty<(string, string)>();
    }

    private static bool IsVowel(char c) => c is 'a' or 'i' or 'u' or 'e' or 'o';

    private static bool IsConsonant(char c) => c >= 'a' && c <= 'z' && !IsVowel(c);
}
