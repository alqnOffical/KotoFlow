using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using KotoFlow.App.Services;
using KotoFlow.Core.Engines;
using KotoFlow.Core.Models;
using InputMode = KotoFlow.Core.Models.InputMode;

namespace KotoFlow.App.Views;

public partial class OnboardingWindow : Window
{
    private readonly AppSettings _settings;
    private readonly TrilingualInputEngine _engine;
    private int _step;

    public event Action<AppSettings>? SettingsUpdated;
    public event Action? GrammarDemoRequested;
    public event Action? Completed;

    public OnboardingWindow(AppSettings settings, TrilingualInputEngine engine)
    {
        InitializeComponent();
        _settings = settings;
        _engine = engine;
        SourceInitialized += (_, _) => ThemeHelper.ApplyToWindow(this, _settings);
        UpdateStepVisuals();
        ApplyTheme();
        SandboxInput.Text = "jintianwoxihuanriyu";
    }

    private void ApplyTheme()
    {
        var palette = ThemeHelper.ApplyToWindow(this, _settings);
        CardBorder.Background = palette.SurfaceBrush;
        CardBorder.BorderBrush = palette.GlassRimBrush;
        TopSheen.Background = palette.TopSpecularBrush;
        Foreground = palette.PrimaryTextBrush;
        SandboxInput.Foreground = palette.PrimaryTextBrush;

        OptFrosted.Background = palette.ElevatedSurfaceBrush;
        OptLiquid.Background = palette.ElevatedSurfaceBrush;
        OptFrosted.BorderBrush = _settings.Material == GlassMaterial.FrostedGlass ? palette.AccentBrush : palette.DividerBrush;
        OptLiquid.BorderBrush = _settings.Material == GlassMaterial.LiquidGlass ? palette.AccentBrush : palette.DividerBrush;

        SandboxResultCard.Background = palette.ElevatedSurfaceBrush;
        SandboxResultCard.BorderBrush = palette.DividerBrush;
        ShortcutCard.Background = palette.ElevatedSurfaceBrush;
        ShortcutCard.BorderBrush = palette.DividerBrush;

        Dot0.Fill = _step == 0 ? palette.AccentBrush : palette.DividerBrush;
        Dot1.Fill = _step == 1 ? palette.AccentBrush : palette.DividerBrush;
        Dot2.Fill = _step == 2 ? palette.AccentBrush : palette.DividerBrush;
    }

    private void UpdateStepVisuals()
    {
        Step0Panel.Visibility = _step == 0 ? Visibility.Visible : Visibility.Collapsed;
        Step1Panel.Visibility = _step == 1 ? Visibility.Visible : Visibility.Collapsed;
        Step2Panel.Visibility = _step == 2 ? Visibility.Visible : Visibility.Collapsed;

        StepCounterText.Text = $"步骤 {_step + 1} / 3";
        PrevBtn.Visibility = _step > 0 ? Visibility.Visible : Visibility.Hidden;
        NextBtn.Content = _step == 2 ? "开始使用 KotoFlow" : "继续";
        ApplyTheme();
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void SelectFrosted_Click(object sender, MouseButtonEventArgs e)
    {
        _settings.Material = GlassMaterial.FrostedGlass;
        ApplyTheme();
        SettingsUpdated?.Invoke(_settings);
    }

    private void SelectLiquid_Click(object sender, MouseButtonEventArgs e)
    {
        _settings.Material = GlassMaterial.LiquidGlass;
        ApplyTheme();
        SettingsUpdated?.Invoke(_settings);
    }

    private void SandboxInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        var raw = SandboxInput.Text.Trim();
        SandboxCandidatesPanel.Children.Clear();

        if (string.IsNullOrEmpty(raw))
        {
            SandboxCandidatesPanel.Children.Add(new TextBlock { Text = "输入拼音试试看，例如 jintianwoxihuanriyu", Opacity = 0.6 });
            return;
        }

        var formatted = TrilingualInputEngine.FormatPreedit(raw, InputMode.ZhToJa);
        SandboxCandidatesPanel.Children.Add(new TextBlock
        {
            Text = $"拼音切分：{formatted}",
            FontSize = 12,
            Opacity = 0.7,
            Margin = new Thickness(0, 0, 0, 6)
        });

        var items = _engine.Query(raw, InputMode.ZhToJa, _settings).Take(4).ToList();
        for (var i = 0; i < items.Count; i++)
        {
            var c = items[i];
            SandboxCandidatesPanel.Children.Add(new TextBlock
            {
                Text = $"{i + 1}.  {c.Text}   [{c.Reading}]   · {c.Meaning}   ({c.ToneTag})",
                FontSize = 13.5,
                Margin = new Thickness(0, 2.5, 0, 2.5),
                TextWrapping = TextWrapping.Wrap
            });
        }
    }

    private void Demo1_Click(object sender, RoutedEventArgs e) => SandboxInput.Text = "jintianwoxihuanriyu";
    private void Demo2_Click(object sender, RoutedEventArgs e) => SandboxInput.Text = "qingqueren";
    private void Demo3_Click(object sender, RoutedEventArgs e) => SandboxInput.Text = "mingtiankaihui";

    private void TryGrammarDemo_Click(object sender, RoutedEventArgs e) => GrammarDemoRequested?.Invoke();

    private void Prev_Click(object sender, RoutedEventArgs e)
    {
        if (_step > 0) { _step--; UpdateStepVisuals(); }
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_step < 2)
        {
            _step++;
            UpdateStepVisuals();
        }
        else
        {
            Finish();
        }
    }

    private void Skip_Click(object sender, RoutedEventArgs e) => Finish();

    private void Finish()
    {
        _settings.HasCompletedOnboarding = true;
        SettingsUpdated?.Invoke(_settings);
        Completed?.Invoke();
        Close();
    }
}
