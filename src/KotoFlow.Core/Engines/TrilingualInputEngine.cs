using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KotoFlow.Core.Data;
using KotoFlow.Core.Models;
using KotoFlow.Core.Services;

namespace KotoFlow.Core.Engines;

/// <summary>
/// Core trilingual input engine supporting full multi-word/sentence Pinyin input,
/// Zh->Ja bilingual translation, English completion/spellcheck, and Japanese Romaji.
/// </summary>
public sealed class TrilingualInputEngine
{
    private readonly UserLexiconStore _userLexicon;

    public TrilingualInputEngine(UserLexiconStore userLexicon)
    {
        _userLexicon = userLexicon;
    }

    public static string FormatPreedit(string rawInput, InputMode mode)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return string.Empty;
        return mode is InputMode.ZhToJa or InputMode.Chinese
            ? PinyinSegmenter.FormatPreedit(rawInput)
            : rawInput;
    }

    public IReadOnlyList<CandidateItem> Query(
        string rawInput,
        InputMode mode,
        AppSettings settings)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
        {
            return Array.Empty<CandidateItem>();
        }

        var query = rawInput.Trim().ToLowerInvariant();
        var results = new List<CandidateItem>();

        // 1. Custom snippets
        foreach (var snippet in settings.Snippets)
        {
            if (snippet.ModeFilter.HasValue && snippet.ModeFilter.Value != mode)
            {
                continue;
            }

            if (snippet.Trigger.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            {
                var exactBoost = snippet.Trigger.Equals(query, StringComparison.OrdinalIgnoreCase) ? 1200 : 750;
                results.Add(new CandidateItem(
                    Text: snippet.Expansion,
                    Reading: snippet.Trigger,
                    Meaning: snippet.Note,
                    ToneTag: "短语",
                    Source: "Snippet",
                    Score: exactBoost + _userLexicon.GetBoost(query, snippet.Expansion),
                    InsertKey: query,
                    ConsumedLength: query.Length));
            }
        }

        // 2. Mode-specific candidates
        switch (mode)
        {
            case InputMode.ZhToJa:
                AppendZhToJaCandidates(query, settings.PreferredTone, results);
                break;
            case InputMode.Chinese:
                AppendChineseCandidates(query, results);
                break;
            case InputMode.English:
                AppendEnglishCandidates(query, results);
                break;
            case InputMode.Japanese:
                AppendJapaneseCandidates(query, results);
                break;
        }

        // 3. Emoji & Kaomoji enrichment
        if (settings.EnableEmojiAndKaomoji)
        {
            AppendEmojiCandidates(query, results);
        }

        return results
            .GroupBy(c => c.Text, StringComparer.Ordinal)
            .Select(g => g.OrderByDescending(x => x.Score).First())
            .OrderByDescending(c => c.Score)
            .ToList();
    }

    public void CommitCandidate(string rawInput, CandidateItem candidate)
    {
        var key = candidate.InsertKey ?? rawInput;
        _userLexicon.RecordSelection(key, candidate.Text);
    }

    public static string ConvertPunctuation(char keyChar, InputMode mode, bool smartPunctuation)
    {
        if (!smartPunctuation || mode == InputMode.English)
        {
            return keyChar.ToString();
        }

        return (mode, keyChar) switch
        {
            (InputMode.ZhToJa or InputMode.Japanese, '.') => "。",
            (InputMode.ZhToJa or InputMode.Japanese, ',') => "、",
            (InputMode.ZhToJa or InputMode.Japanese, '?') => "？",
            (InputMode.ZhToJa or InputMode.Japanese, '!') => "！",
            (InputMode.ZhToJa or InputMode.Japanese, '[') => "「",
            (InputMode.ZhToJa or InputMode.Japanese, ']') => "」",
            (InputMode.Chinese, '.') => "。",
            (InputMode.Chinese, ',') => "，",
            (InputMode.Chinese, '?') => "？",
            (InputMode.Chinese, '!') => "！",
            (InputMode.Chinese, ';') => "；",
            (InputMode.Chinese, ':') => "：",
            _ => keyChar.ToString()
        };
    }

    private void AppendZhToJaCandidates(string query, JapaneseTone preferredTone, List<CandidateItem> results)
    {
        // A. Direct & prefix matches in BilingualEntries
        foreach (var entry in BuiltInLexicon.BilingualEntries)
        {
            var isExact = entry.Pinyin.Equals(query, StringComparison.OrdinalIgnoreCase);
            var isPrefix = !isExact && entry.Pinyin.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            if (!isExact && !isPrefix)
            {
                continue;
            }

            var matchScore = isExact ? 580.0 : 300.0 - (entry.Pinyin.Length - query.Length) * 8.0;
            matchScore += entry.BaseFrequency;

            AddToneVariant(entry.JapanesePolite, entry.ReadingPolite, entry.Chinese, "敬",
                matchScore + (preferredTone == JapaneseTone.Polite ? 80 : 0), query, query.Length, results);

            if (entry.JapaneseCasual != entry.JapanesePolite)
            {
                AddToneVariant(entry.JapaneseCasual, entry.ReadingCasual, entry.Chinese, "口",
                    matchScore + (preferredTone == JapaneseTone.Casual ? 80 : -15), query, query.Length, results);
            }

            if (entry.JapaneseBusiness != entry.JapanesePolite)
            {
                AddToneVariant(entry.JapaneseBusiness, entry.ReadingBusiness, entry.Chinese, "商",
                    matchScore + (preferredTone == JapaneseTone.Business ? 80 : -20), query, query.Length, results);
            }
        }

        // B. Continuous multi-word sentence composition for Zh->Ja (never fails on long input)
        var composed = ComposeMultiWordZhToJa(query, preferredTone);
        if (composed is not null)
        {
            results.Add(composed with
            {
                Score = composed.Score + _userLexicon.GetBoost(query, composed.Text)
            });
        }

        // C. Leading phrase partial-commit candidates (e.g. typing "jintianwoxihuan" allows committing "今日" first)
        foreach (var entry in BuiltInLexicon.BilingualEntries
                     .Where(e => e.Pinyin.Length < query.Length &&
                                 query.StartsWith(e.Pinyin, StringComparison.OrdinalIgnoreCase))
                     .OrderByDescending(e => e.Pinyin.Length)
                     .Take(3))
        {
            var (ja, rd, tag) = PickTone(entry, preferredTone);
            results.Add(new CandidateItem(
                Text: ja,
                Reading: rd,
                Meaning: $"{entry.Chinese}（分段选词）",
                ToneTag: tag,
                Source: "PartialBilingual",
                Score: 410 + entry.Pinyin.Length * 10 + _userLexicon.GetBoost(entry.Pinyin, ja),
                InsertKey: entry.Pinyin,
                ConsumedLength: entry.Pinyin.Length));
        }

        // D. Multi-word Chinese fallback so user can always see/pick the Chinese original too
        var zhComposed = ComposeMultiWordChinese(query);
        if (zhComposed is not null)
        {
            results.Add(new CandidateItem(
                Text: zhComposed,
                Reading: PinyinSegmenter.FormatPreedit(query),
                Meaning: "中文原句",
                ToneTag: "中",
                Source: "ZhFallback",
                Score: 260 + _userLexicon.GetBoost(query, zhComposed),
                InsertKey: query,
                ConsumedLength: query.Length));
        }
    }

    private void AddToneVariant(
        string japanese,
        string reading,
        string chinese,
        string tag,
        double baseScore,
        string query,
        int consumedLen,
        List<CandidateItem> results)
    {
        results.Add(new CandidateItem(
            Text: japanese,
            Reading: reading,
            Meaning: chinese,
            ToneTag: tag,
            Source: "Bilingual",
            Score: baseScore + _userLexicon.GetBoost(query, japanese),
            InsertKey: query,
            ConsumedLength: consumedLen));
    }

    private static (string Ja, string Reading, string Tag) PickTone(BilingualEntry entry, JapaneseTone tone) =>
        tone switch
        {
            JapaneseTone.Casual => (entry.JapaneseCasual, entry.ReadingCasual, "口"),
            JapaneseTone.Business => (entry.JapaneseBusiness, entry.ReadingBusiness, "商"),
            _ => (entry.JapanesePolite, entry.ReadingPolite, "敬")
        };

    private static CandidateItem? ComposeMultiWordZhToJa(string query, JapaneseTone tone)
    {
        var tokens = PinyinSegmenter.Segment(query);
        if (tokens.Count < 2)
        {
            return null;
        }

        var jaParts = new List<string>();
        var readingParts = new List<string>();
        var zhParts = new List<string>();
        var matchedBilingualCount = 0;

        var i = 0;
        while (i < tokens.Count)
        {
            BilingualEntry? bestEntry = null;
            var bestSpan = 0;

            // Try longest multi-syllable bilingual phrase starting at token i
            for (var span = Math.Min(6, tokens.Count - i); span >= 1; span--)
            {
                var combined = string.Concat(tokens.Skip(i).Take(span));
                var found = BuiltInLexicon.BilingualEntries.FirstOrDefault(
                    e => e.Pinyin.Equals(combined, StringComparison.OrdinalIgnoreCase));
                if (found is not null)
                {
                    bestEntry = found;
                    bestSpan = span;
                    break;
                }
            }

            if (bestEntry is not null)
            {
                var (ja, rd, _) = PickTone(bestEntry, tone);
                jaParts.Add(ja);
                readingParts.Add(rd);
                zhParts.Add(bestEntry.Chinese);
                matchedBilingualCount++;
                i += bestSpan;
            }
            else
            {
                // Fallback to Chinese multi-syllable word or single syllable character
                var tok = tokens[i];
                var zhChar = LookupBestChineseForSyllable(tok);
                jaParts.Add(zhChar);
                readingParts.Add(tok);
                zhParts.Add(zhChar);
                i++;
            }
        }

        if (matchedBilingualCount == 0)
        {
            return null;
        }

        var tag = tone switch
        {
            JapaneseTone.Casual => "口",
            JapaneseTone.Business => "商",
            _ => "敬"
        };

        return new CandidateItem(
            Text: string.Join("", jaParts),
            Reading: string.Join(" ", readingParts),
            Meaning: string.Join("", zhParts),
            ToneTag: tag,
            Source: "Compound",
            Score: 680.0 + matchedBilingualCount * 15,
            InsertKey: query,
            ConsumedLength: query.Length);
    }

    private void AppendChineseCandidates(string query, List<CandidateItem> results)
    {
        // 1. Exact & prefix phrase matches (BuiltIn + High-Frequency Phrase Lexicon)
        foreach (var dict in new[] { ChinesePhraseLexicon.Phrases, BuiltInLexicon.ChinesePinyinMap })
        {
            foreach (var kv in dict)
            {
                var isExact = kv.Key.Equals(query, StringComparison.OrdinalIgnoreCase);
                var isPrefix = !isExact && kv.Key.StartsWith(query, StringComparison.OrdinalIgnoreCase);
                if (!isExact && !isPrefix) continue;

                for (var i = 0; i < kv.Value.Length; i++)
                {
                    var word = kv.Value[i];
                    var baseScore = (isExact ? 740.0 : 350.0) - i * 10.0;
                    results.Add(new CandidateItem(
                        Text: word,
                        Reading: kv.Key,
                        Meaning: "词组",
                        ToneTag: "拼",
                        Source: "ChineseDict",
                        Score: baseScore + _userLexicon.GetBoost(query, word),
                        InsertKey: query,
                        ConsumedLength: query.Length));
                }
            }
        }

        // 2. Full multi-word sentence composition via DP Pinyin segmentation
        var composed = ComposeMultiWordChinese(query);
        if (!string.IsNullOrEmpty(composed))
        {
            results.Add(new CandidateItem(
                Text: composed,
                Reading: PinyinSegmenter.FormatPreedit(query),
                Meaning: "整句联想",
                ToneTag: "句",
                Source: "ChineseSentence",
                Score: 690.0 + _userLexicon.GetBoost(query, composed),
                InsertKey: query,
                ConsumedLength: query.Length));
        }

        // 3. Partial-commit leading words & single-character candidates for the first syllable
        var tokens = PinyinSegmenter.Segment(query);
        if (tokens.Count > 1)
        {
            // Leading multi-syllable phrase match
            for (var span = Math.Min(4, tokens.Count - 1); span >= 2; span--)
            {
                var prefixPy = string.Concat(tokens.Take(span));
                if (ChinesePhraseLexicon.Phrases.TryGetValue(prefixPy, out var phraseWords) ||
                    BuiltInLexicon.ChinesePinyinMap.TryGetValue(prefixPy, out phraseWords))
                {
                    results.Add(new CandidateItem(
                        Text: phraseWords[0],
                        Reading: prefixPy,
                        Meaning: "分段选词",
                        ToneTag: "词",
                        Source: "ChinesePartial",
                        Score: 540.0 + span * 15 + _userLexicon.GetBoost(prefixPy, phraseWords[0]),
                        InsertKey: prefixPy,
                        ConsumedLength: prefixPy.Length));
                }
            }
        }

        // Single-syllable candidates for the first token (so user can always pick any individual character)
        if (tokens.Count >= 1)
        {
            var firstSyllable = tokens[0];
            if (PinyinSyllableTable.Syllables.TryGetValue(firstSyllable, out var chars))
            {
                var limit = tokens.Count == 1 ? Math.Min(12, chars.Length) : Math.Min(5, chars.Length);
                for (var i = 0; i < limit; i++)
                {
                    var ch = chars[i];
                    var baseScore = (tokens.Count == 1 ? 580.0 : 440.0) - i * 8.0;
                    results.Add(new CandidateItem(
                        Text: ch,
                        Reading: firstSyllable,
                        Meaning: tokens.Count == 1 ? "单字" : "首字",
                        ToneTag: "字",
                        Source: "ChineseChar",
                        Score: baseScore + _userLexicon.GetBoost(firstSyllable, ch),
                        InsertKey: firstSyllable,
                        ConsumedLength: firstSyllable.Length));
                }
            }
            else
            {
                // Mid-typing prefix match (e.g. "zh" -> matches "zhi", "zhong", "zhe"...)
                foreach (var kv in PinyinSyllableTable.Syllables
                             .Where(k => k.Key.StartsWith(firstSyllable, StringComparison.Ordinal))
                             .Take(5))
                {
                    results.Add(new CandidateItem(
                        Text: kv.Value[0],
                        Reading: kv.Key,
                        Meaning: "简拼",
                        ToneTag: "字",
                        Source: "ChinesePrefix",
                        Score: 310 + _userLexicon.GetBoost(kv.Key, kv.Value[0]),
                        InsertKey: kv.Key,
                        ConsumedLength: firstSyllable.Length));
                }
            }
        }

        // 4. Mixed English word suggestion inside Chinese mode
        if (query.Length >= 2)
        {
            foreach (var en in BuiltInLexicon.EnglishVocabulary)
            {
                if (en.Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(new CandidateItem(en, en, "英文直出", "英", "MixedEn",
                        280 + _userLexicon.GetBoost(query, en), query, query.Length));
                    break;
                }
            }
        }
    }

    private static string? ComposeMultiWordChinese(string query)
    {
        var tokens = PinyinSegmenter.Segment(query);
        if (tokens.Count < 2) return null;

        var sb = new StringBuilder();
        var i = 0;
        while (i < tokens.Count)
        {
            string? matchedWord = null;
            var bestSpan = 0;

            for (var span = Math.Min(6, tokens.Count - i); span >= 2; span--)
            {
                var combined = string.Concat(tokens.Skip(i).Take(span));
                if (ChinesePhraseLexicon.Phrases.TryGetValue(combined, out var words) ||
                    BuiltInLexicon.ChinesePinyinMap.TryGetValue(combined, out words))
                {
                    matchedWord = words[0];
                    bestSpan = span;
                    break;
                }
                var bi = BuiltInLexicon.BilingualEntries.FirstOrDefault(
                    e => e.Pinyin.Equals(combined, StringComparison.OrdinalIgnoreCase));
                if (bi is not null)
                {
                    matchedWord = bi.Chinese;
                    bestSpan = span;
                    break;
                }
            }

            if (matchedWord is not null)
            {
                sb.Append(matchedWord);
                i += bestSpan;
            }
            else
            {
                sb.Append(LookupBestChineseForSyllable(tokens[i]));
                i++;
            }
        }

        return sb.Length > 0 ? sb.ToString() : null;
    }

    private static string LookupBestChineseForSyllable(string syllable)
    {
        if (PinyinSyllableTable.Syllables.TryGetValue(syllable, out var chars) && chars.Length > 0)
        {
            return chars[0];
        }

        var prefixMatch = PinyinSyllableTable.Syllables
            .FirstOrDefault(kv => kv.Key.StartsWith(syllable, StringComparison.Ordinal));
        return prefixMatch.Value is { Length: > 0 } ? prefixMatch.Value[0] : syllable;
    }

    private void AppendEnglishCandidates(string query, List<CandidateItem> results)
    {
        results.Add(new CandidateItem(
            Text: query,
            Reading: "",
            Meaning: "原样输入",
            ToneTag: "EN",
            Source: "Raw",
            Score: 150 + _userLexicon.GetBoost(query, query),
            InsertKey: query,
            ConsumedLength: query.Length));

        foreach (var word in BuiltInLexicon.EnglishVocabulary)
        {
            if (word.Equals(query, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(new CandidateItem(word, "", "Exact match", "EN", "EnglishDict",
                    700 + _userLexicon.GetBoost(query, word), query, query.Length));
            }
            else if (word.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            {
                var score = 500.0 - (word.Length - query.Length) * 5.0;
                results.Add(new CandidateItem(word, "", "Completion", "EN", "EnglishDict",
                    score + _userLexicon.GetBoost(query, word), query, query.Length));
            }
            else if (query.Length >= 4 && Math.Abs(word.Length - query.Length) <= 1 && IsEditDistanceOne(query, word))
            {
                results.Add(new CandidateItem(word, "", "拼写纠正", "纠", "SpellCheck",
                    340 + _userLexicon.GetBoost(query, word), query, query.Length));
            }
        }
    }

    private void AppendJapaneseCandidates(string query, List<CandidateItem> results)
    {
        var hiragana = RomajiConverter.ToHiragana(query);
        var katakana = RomajiConverter.ToKatakana(hiragana);

        foreach (var (kanji, meaning) in RomajiConverter.LookupKanji(hiragana))
        {
            results.Add(new CandidateItem(
                Text: kanji,
                Reading: hiragana,
                Meaning: meaning,
                ToneTag: "漢",
                Source: "Kanji",
                Score: 650 + _userLexicon.GetBoost(query, kanji),
                InsertKey: query,
                ConsumedLength: query.Length));
        }

        if (!string.IsNullOrEmpty(hiragana))
        {
            results.Add(new CandidateItem(
                Text: hiragana,
                Reading: query,
                Meaning: "平假名",
                ToneTag: "あ",
                Source: "Hiragana",
                Score: 520 + _userLexicon.GetBoost(query, hiragana),
                InsertKey: query,
                ConsumedLength: query.Length));
        }

        if (!string.IsNullOrEmpty(katakana) && katakana != hiragana)
        {
            results.Add(new CandidateItem(
                Text: katakana,
                Reading: query,
                Meaning: "片假名",
                ToneTag: "ア",
                Source: "Katakana",
                Score: 420 + _userLexicon.GetBoost(query, katakana),
                InsertKey: query,
                ConsumedLength: query.Length));
        }
    }

    private void AppendEmojiCandidates(string query, List<CandidateItem> results)
    {
        foreach (var kv in BuiltInLexicon.EmojiAndKaomoji)
        {
            if (kv.Key.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            {
                var isExact = kv.Key.Equals(query, StringComparison.OrdinalIgnoreCase);
                foreach (var (symbol, label) in kv.Value)
                {
                    results.Add(new CandidateItem(
                        Text: symbol,
                        Reading: kv.Key,
                        Meaning: label,
                        ToneTag: "颜",
                        Source: "Emoji",
                        Score: (isExact ? 460 : 210) + _userLexicon.GetBoost(query, symbol),
                        InsertKey: query,
                        ConsumedLength: query.Length));
                }
            }
        }
    }

    private static bool IsEditDistanceOne(string a, string b)
    {
        if (Math.Abs(a.Length - b.Length) > 1) return false;
        var i = 0;
        var j = 0;
        var edits = 0;

        while (i < a.Length && j < b.Length)
        {
            if (a[i] == b[j]) { i++; j++; }
            else
            {
                if (++edits > 1) return false;
                if (a.Length > b.Length) i++;
                else if (b.Length > a.Length) j++;
                else { i++; j++; }
            }
        }

        if (i < a.Length || j < b.Length) edits++;
        return edits == 1;
    }
}
