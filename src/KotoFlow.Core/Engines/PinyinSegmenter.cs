using System;
using System.Collections.Generic;
using System.Linq;
using KotoFlow.Core.Data;

namespace KotoFlow.Core.Engines;

/// <summary>
/// Dynamic-programming Pinyin segmenter that splits continuous multi-word Pinyin strings
/// (e.g. "jintianwoxihuanriyu") into valid syllable tokens for full sentence input.
/// </summary>
public static class PinyinSegmenter
{
    public static IReadOnlyList<string> Segment(string rawPinyin)
    {
        if (string.IsNullOrWhiteSpace(rawPinyin))
        {
            return Array.Empty<string>();
        }

        var s = rawPinyin.ToLowerInvariant().Replace("'", "").Trim();
        var n = s.Length;
        if (n == 0) return Array.Empty<string>();

        // DP: minimize number of tokens (prefer longest valid syllables) and unmatched characters
        var dpCost = new int[n + 1];
        var dpPrev = new int[n + 1];
        Array.Fill(dpCost, int.MaxValue / 4);
        dpCost[0] = 0;

        for (var i = 0; i < n; i++)
        {
            if (dpCost[i] >= int.MaxValue / 8) continue;

            // Try valid Pinyin syllables of length 1..6
            for (var len = 1; len <= 6 && i + len <= n; len++)
            {
                var sub = s.Substring(i, len);
                if (PinyinSyllableTable.Syllables.ContainsKey(sub))
                {
                    // Prefer longer syllables (cost 10 per syllable, slight bonus for length)
                    var cost = dpCost[i] + 10;
                    if (cost < dpCost[i + len])
                    {
                        dpCost[i + len] = cost;
                        dpPrev[i + len] = i;
                    }
                }
            }

            // Fallback: prefix match at the end of string (user is mid-typing a syllable like "zh" or "xi")
            if (i < n)
            {
                var rem = s[i..];
                if (rem.Length <= 5 && PinyinSyllableTable.Syllables.Keys.Any(k => k.StartsWith(rem, StringComparison.Ordinal)))
                {
                    var cost = dpCost[i] + 12;
                    if (cost < dpCost[n])
                    {
                        dpCost[n] = cost;
                        dpPrev[n] = i;
                    }
                }
            }

            // Single-character fallback so segmentation never fails
            var fallbackCost = dpCost[i] + 25;
            if (fallbackCost < dpCost[i + 1])
            {
                dpCost[i + 1] = fallbackCost;
                dpPrev[i + 1] = i;
            }
        }

        var tokens = new List<string>();
        var cur = n;
        while (cur > 0)
        {
            var prev = dpPrev[cur];
            tokens.Add(s.Substring(prev, cur - prev));
            cur = prev;
        }
        tokens.Reverse();
        return tokens;
    }

    public static string FormatPreedit(string rawPinyin)
    {
        var tokens = Segment(rawPinyin);
        return tokens.Count == 0 ? rawPinyin : string.Join("'", tokens);
    }
}
