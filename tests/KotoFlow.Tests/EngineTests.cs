using System;
using System.IO;
using System.Linq;
using KotoFlow.Core.Engines;
using KotoFlow.Core.Models;
using KotoFlow.Core.Services;
using Xunit;

namespace KotoFlow.Tests;

public class EngineTests
{
    private static (TrilingualInputEngine Engine, UserLexiconStore Lexicon, AppSettings Settings) CreateFixture()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"kotoflow_test_{Guid.NewGuid():N}.json");
        var lexicon = new UserLexiconStore(tempPath);
        var engine = new TrilingualInputEngine(lexicon);
        var settings = new AppSettings();
        return (engine, lexicon, settings);
    }

    [Fact]
    public void ZhToJa_ReturnsBilingualCandidatesWithToneTags()
    {
        var (engine, _, settings) = CreateFixture();
        var results = engine.Query("jintiantianqizhenhao", InputMode.ZhToJa, settings);

        Assert.NotEmpty(results);
        var top = results[0];
        Assert.Equal("今日は本当にいい天気ですね", top.Text);
        Assert.Equal("今天天气真好", top.Meaning);
        Assert.Equal("敬", top.ToneTag);
        Assert.Contains(results, r => r.ToneTag == "口");
        Assert.Contains(results, r => r.ToneTag == "商");
    }

    [Fact]
    public void ZhToJa_CompoundSegmentationWorks()
    {
        var (engine, _, settings) = CreateFixture();
        var results = engine.Query("jintiankaihui", InputMode.ZhToJa, settings);

        Assert.Contains(results, r => r.Text.Contains("今日") && r.Text.Contains("会議"));
    }

    [Fact]
    public void ChineseMode_ReturnsPinyinAndMixedEnglish()
    {
        var (engine, _, settings) = CreateFixture();
        var zhResults = engine.Query("nihao", InputMode.Chinese, settings);
        Assert.Contains(zhResults, r => r.Text == "你好");

        var mixedResults = engine.Query("code", InputMode.Chinese, settings);
        Assert.Contains(mixedResults, r => r.Text == "code");
    }

    [Fact]
    public void EnglishMode_CompletesAndSpellChecks()
    {
        var (engine, _, settings) = CreateFixture();
        var completions = engine.Query("keyb", InputMode.English, settings);
        Assert.Contains(completions, r => r.Text == "keyboard");

        var spell = engine.Query("keyboad", InputMode.English, settings);
        Assert.Contains(spell, r => r.Text == "keyboard" && r.Source == "SpellCheck");
    }

    [Fact]
    public void JapaneseMode_ConvertsRomajiToKanaAndKanji()
    {
        Assert.Equal("こんにちは", RomajiConverter.ToHiragana("konnichiha"));
        Assert.Equal("きって", RomajiConverter.ToHiragana("kitte"));
        Assert.Equal("カタカナ", RomajiConverter.ToKatakana("かたかな"));

        var (engine, _, settings) = CreateFixture();
        var results = engine.Query("nihongo", InputMode.Japanese, settings);
        Assert.Contains(results, r => r.Text == "日本語");
        Assert.Contains(results, r => r.Text == "にほんご");
    }

    [Fact]
    public void UserLexicon_BoostsRepeatedSelections()
    {
        var (engine, lexicon, settings) = CreateFixture();
        var initial = engine.Query("nihao", InputMode.ZhToJa, settings);
        var casual = initial.First(r => r.ToneTag == "口");

        for (var i = 0; i < 6; i++)
        {
            engine.CommitCandidate("nihao", casual);
        }

        var updated = engine.Query("nihao", InputMode.ZhToJa, settings);
        Assert.Equal(casual.Text, updated[0].Text);
        Assert.True(lexicon.EntryCount > 0);
    }

    [Fact]
    public void OfflineGrammarChecker_FixesParticlesConjugationAndRedundantDesu()
    {
        var checker = new OfflineGrammarChecker();
        var result = checker.Check("私は日本語を上手です、昨日学校を行きましたです。");

        Assert.NotEmpty(result.Issues);
        Assert.Contains("日本語が上手", result.CorrectedText);
        Assert.Contains("学校へ行きました。", result.CorrectedText);
        Assert.DoesNotContain("ましたです", result.CorrectedText);
    }

    [Fact]
    public void SmartPunctuation_ConvertsBasedOnMode()
    {
        Assert.Equal("。", TrilingualInputEngine.ConvertPunctuation('.', InputMode.ZhToJa, true));
        Assert.Equal("、", TrilingualInputEngine.ConvertPunctuation(',', InputMode.ZhToJa, true));
        Assert.Equal("，", TrilingualInputEngine.ConvertPunctuation(',', InputMode.Chinese, true));
        Assert.Equal(".", TrilingualInputEngine.ConvertPunctuation('.', InputMode.English, true));
    }

    [Fact]
    public void MultiWordPinyin_SegmentsAndComposesLongChineseAndZhToJa()
    {
        var (engine, _, settings) = CreateFixture();

        var segmented = PinyinSegmenter.FormatPreedit("jintianwoxihuanriyu");
        Assert.Equal("jin'tian'wo'xi'huan'ri'yu", segmented);

        var zhResults = engine.Query("jintianwoxihuanriyu", InputMode.Chinese, settings);
        Assert.Contains(zhResults, r => r.Text == "今天我喜欢日语");

        var maosiResults = engine.Query("maosi", InputMode.Chinese, settings);
        Assert.Equal("貌似", maosiResults[0].Text);

        var glassResults = engine.Query("maoboli", InputMode.Chinese, settings);
        Assert.Equal("毛玻璃", glassResults[0].Text);

        var zhToJaSentence = engine.Query("ganjuehaishiyouwenti", InputMode.ZhToJa, settings);
        Assert.Contains(zhToJaSentence, r => r.Text.Contains("問題があります"));

        var jaResults = engine.Query("jintianwoxihuanriyu", InputMode.ZhToJa, settings);
        Assert.Contains(jaResults, r => r.Text.Contains("今日") && r.Text.Contains("日本語"));
        Assert.Contains(jaResults, r => r.Source == "PartialBilingual" && r.ConsumedLength == "jintian".Length);
    }

    [Fact]
    public void DefaultSettings_UseFrostedGlassAndAppleFontStack()
    {
        var settings = new AppSettings();
        Assert.Equal(GlassMaterial.FrostedGlass, settings.Material);
        Assert.False(settings.HasCompletedOnboarding);
        Assert.Contains("PingFang SC", settings.FontFamily);
    }
}
