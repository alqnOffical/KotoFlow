using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace KotoFlow.Core.Services;

/// <summary>
/// Tracks user selection frequencies locally for adaptive candidate ranking.
/// </summary>
public sealed class UserLexiconStore
{
    private readonly ConcurrentDictionary<string, int> _frequencies = new(StringComparer.Ordinal);
    public string FilePath { get; }

    public UserLexiconStore(string? customPath = null)
    {
        if (!string.IsNullOrWhiteSpace(customPath))
        {
            FilePath = customPath;
        }
        else
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KotoFlow");
            FilePath = Path.Combine(dir, "user_lexicon.json");
        }

        Load();
    }

    public void RecordSelection(string inputKey, string candidateText)
    {
        if (string.IsNullOrWhiteSpace(inputKey) || string.IsNullOrWhiteSpace(candidateText))
        {
            return;
        }

        var key = BuildKey(inputKey, candidateText);
        _frequencies.AddOrUpdate(key, 1, (_, count) => Math.Min(count + 1, 10000));
        Save();
    }

    public int GetBoost(string inputKey, string candidateText)
    {
        if (string.IsNullOrWhiteSpace(inputKey) || string.IsNullOrWhiteSpace(candidateText))
        {
            return 0;
        }

        return _frequencies.TryGetValue(BuildKey(inputKey, candidateText), out var count)
            ? count * 25
            : 0;
    }

    public int EntryCount => _frequencies.Count;

    public void Reset()
    {
        _frequencies.Clear();
        Save();
    }

    public void ExportTo(string targetPath)
    {
        var json = JsonSerializer.Serialize(_frequencies, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(targetPath, json);
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return;
            }

            var json = File.ReadAllText(FilePath);
            var loaded = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            if (loaded is null)
            {
                return;
            }

            foreach (var kv in loaded)
            {
                _frequencies[kv.Key] = kv.Value;
            }
        }
        catch
        {
            // Keep empty lexicon on corrupted file rather than crashing input flow.
        }
    }

    private void Save()
    {
        try
        {
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(_frequencies);
            File.WriteAllText(FilePath, json);
        }
        catch
        {
            // Ignore transient IO failures while typing.
        }
    }

    private static string BuildKey(string inputKey, string candidateText) =>
        $"{inputKey.ToLowerInvariant()}::{candidateText}";
}
