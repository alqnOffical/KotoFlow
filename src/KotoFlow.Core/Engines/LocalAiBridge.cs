using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KotoFlow.Core.Models;

namespace KotoFlow.Core.Engines;

/// <summary>
/// Optional zero-GPU local GGUF bridge (via llama-cli) with idle auto-unload tracking.
/// When no model is configured or AiTier is Off, consumes 0 bytes of memory.
/// </summary>
public sealed class LocalAiBridge
{
    private DateTime _lastActiveUtc = DateTime.MinValue;

    public bool IsConfigured(AppSettings settings) =>
        settings.AiTier != AiTier.Off &&
        !string.IsNullOrWhiteSpace(settings.LlamaCliPath) &&
        !string.IsNullOrWhiteSpace(settings.LocalModelPath) &&
        File.Exists(settings.LlamaCliPath) &&
        File.Exists(settings.LocalModelPath);

    public string GetStatusSummary(AppSettings settings)
    {
        if (settings.AiTier == AiTier.Off)
        {
            return "极简零 AI 模式（纯词典 + 规则，0 额外内存）";
        }

        if (!IsConfigured(settings))
        {
            return $"已选 {settings.AiTier} 档位（未挂载 GGUF 模型，当前由零负担内置引擎接管）";
        }

        var idleSpan = DateTime.UtcNow - _lastActiveUtc;
        if (_lastActiveUtc == DateTime.MinValue || idleSpan.TotalMinutes >= settings.IdleUnloadMinutes)
        {
            return "本地模型待命中（已自动休眠释放内存）";
        }

        return $"本地模型就绪（限制 {settings.MaxCpuThreads} 线程，无显卡模式）";
    }

    public async Task<string?> TryTranslateZhToJaAsync(
        string chineseText,
        JapaneseTone tone,
        AppSettings settings,
        CancellationToken ct = default)
    {
        if (!IsConfigured(settings) || string.IsNullOrWhiteSpace(chineseText))
        {
            return null;
        }

        var toneDesc = tone switch
        {
            JapaneseTone.Casual => "casual spoken Japanese",
            JapaneseTone.Business => "formal Japanese business keigo",
            _ => "polite Japanese (desu/masu)"
        };

        var prompt = $"Translate this Chinese phrase into {toneDesc}. Output only the Japanese sentence:\n{chineseText}";
        return await RunLlamaCliAsync(prompt, settings, ct);
    }

    public async Task<string?> TryCheckGrammarAsync(
        string text,
        JapaneseTone tone,
        AppSettings settings,
        CancellationToken ct = default)
    {
        if (!IsConfigured(settings) || string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var prompt = $"Correct any Japanese grammar, particle, or phrasing errors in the following text ({tone} style). Output only the corrected Japanese:\n{text}";
        return await RunLlamaCliAsync(prompt, settings, ct);
    }

    private async Task<string?> RunLlamaCliAsync(string prompt, AppSettings settings, CancellationToken ct)
    {
        try
        {
            _lastActiveUtc = DateTime.UtcNow;
            var threads = Math.Clamp(settings.MaxCpuThreads, 1, Environment.ProcessorCount);

            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = settings.LlamaCliPath,
                    Arguments = $"-m \"{settings.LocalModelPath}\" -t {threads} -n 96 --temp 0.2 -p \"{prompt.Replace("\"", "\\\"")}\" --no-display-prompt",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var outputTask = process.StandardOutput.ReadToEndAsync(ct);
            await process.WaitForExitAsync(ct);
            var output = (await outputTask).Trim();
            return string.IsNullOrWhiteSpace(output) ? null : output;
        }
        catch
        {
            return null;
        }
    }
}
