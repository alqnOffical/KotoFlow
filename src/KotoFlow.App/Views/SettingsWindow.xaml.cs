using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KotoFlow.App.Services;
using KotoFlow.Core.Engines;
using KotoFlow.Core.Models;
using KotoFlow.Core.Services;
using Microsoft.Win32;
using InputMode = KotoFlow.Core.Models.InputMode;

namespace KotoFlow.App.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly UserLexiconStore _userLexicon;
    private readonly LocalAiBridge _aiBridge;
    private bool _isLoading = true;

    public event Action<AppSettings>? SettingsSaved;
    public event Action? OpenOnboardingRequested;

    public SettingsWindow(AppSettings settings, UserLexiconStore userLexicon, LocalAiBridge aiBridge)
    {
        InitializeComponent();
        _settings = settings;
        _userLexicon = userLexicon;
        _aiBridge = aiBridge;

        LoadValues();
        _isLoading = false;
        SourceInitialized += (_, _) => ThemeHelper.ApplyToWindow(this, _settings);
        ApplyThemeVisuals();
    }

    private void ApplyThemeVisuals()
    {
        var palette = ThemeHelper.ApplyToWindow(this, _settings);
        WindowBorder.Background = palette.SurfaceBrush;
        WindowBorder.BorderBrush = palette.GlassRimBrush;
        TopSheen.Background = palette.TopSpecularBrush;

        SidebarBorder.Background = palette.ElevatedSurfaceBrush;
        SidebarBorder.BorderBrush = palette.DividerBrush;

        BrandTitle.Foreground = palette.PrimaryTextBrush;
        BrandSub.Foreground = palette.SecondaryTextBrush;
        Foreground = palette.PrimaryTextBrush;
        NavList.Foreground = palette.PrimaryTextBrush;

        var cards = new[] { CardGen1, CardGen2, CardGen3, CardInp1, CardInp2, CardApp2, CardAi1, CardAi2, CardDict1, CardDict2, CardAbout };
        foreach (var card in cards)
        {
            card.Background = palette.ElevatedSurfaceBrush;
            card.BorderBrush = palette.DividerBrush;
        }

        CardFrosted.Background = palette.ElevatedSurfaceBrush;
        CardLiquid.Background = palette.ElevatedSurfaceBrush;
        CardFrosted.BorderBrush = _settings.Material == GlassMaterial.FrostedGlass ? palette.AccentBrush : palette.DividerBrush;
        CardLiquid.BorderBrush = _settings.Material == GlassMaterial.LiquidGlass ? palette.AccentBrush : palette.DividerBrush;
    }

    private void LoadValues()
    {
        ChkShowFloatingBar.IsChecked = _settings.ShowFloatingBar;
        ChkShowTray.IsChecked = _settings.ShowTrayIcon;
        ChkShiftTap.IsChecked = _settings.ShiftTapCyclesMode;
        ChkCapsLock.IsChecked = _settings.CapsLockSwitchesEnglish;
        CmbDefaultMode.SelectedIndex = (int)_settings.DefaultMode;

        ChkBilingual.IsChecked = _settings.ShowBilingualComparison;
        ChkFurigana.IsChecked = _settings.ShowFurigana;
        ChkLiveConv.IsChecked = _settings.LiveConversion;
        ChkSmartPunct.IsChecked = _settings.SmartPunctuation;
        ChkAutoSpace.IsChecked = _settings.AutoSpaceBetweenCjkAndLatin;
        ChkEmoji.IsChecked = _settings.EnableEmojiAndKaomoji;
        CmbPreferredTone.SelectedIndex = (int)_settings.PreferredTone;

        CmbTheme.SelectedIndex = (int)_settings.Theme;
        CmbLayout.SelectedIndex = (int)_settings.Layout;
        SldOpacity.Value = _settings.AcrylicOpacity;
        SldFontSize.Value = _settings.FontSize;
        SldPageSize.Value = _settings.PageSize;

        CmbAiTier.SelectedIndex = (int)_settings.AiTier;
        SldThreads.Maximum = Math.Max(2, Environment.ProcessorCount);
        SldThreads.Value = Math.Clamp(_settings.MaxCpuThreads, 1, (int)SldThreads.Maximum);
        SldIdleMinutes.Value = _settings.IdleUnloadMinutes;
        TxtLlamaPath.Text = _settings.LlamaCliPath;
        TxtModelPath.Text = _settings.LocalModelPath;
        TxtAiStatus.Text = $"当前状态：{_aiBridge.GetStatusSummary(_settings)}";

        RefreshLexiconAndSnippets();
    }

    private void RefreshLexiconAndSnippets()
    {
        TxtLexiconStats.Text = $"已记录本地自学习词频条目：{_userLexicon.EntryCount} 条";
        LstSnippets.Items.Clear();
        foreach (var s in _settings.Snippets)
        {
            LstSnippets.Items.Add($"{s.Trigger}  →  {s.Expansion}  ({s.Note})");
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void SelectFrosted_Click(object sender, MouseButtonEventArgs e)
    {
        _settings.Material = GlassMaterial.FrostedGlass;
        ApplyThemeVisuals();
        SettingsSaved?.Invoke(_settings);
    }

    private void SelectLiquid_Click(object sender, MouseButtonEventArgs e)
    {
        _settings.Material = GlassMaterial.LiquidGlass;
        ApplyThemeVisuals();
        SettingsSaved?.Invoke(_settings);
    }

    private void PreviewChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isLoading) return;
        _settings.Theme = (ThemePreference)Math.Max(0, CmbTheme.SelectedIndex);
        ApplyThemeVisuals();
        SettingsSaved?.Invoke(_settings);
    }

    private void SldOpacity_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isLoading) return;
        _settings.AcrylicOpacity = SldOpacity.Value;
        ApplyThemeVisuals();
    }

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PanelGeneral is null) return;
        var idx = NavList.SelectedIndex;
        PanelGeneral.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
        PanelInput.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
        PanelAppearance.Visibility = idx == 2 ? Visibility.Visible : Visibility.Collapsed;
        PanelAi.Visibility = idx == 3 ? Visibility.Visible : Visibility.Collapsed;
        PanelDict.Visibility = idx == 4 ? Visibility.Visible : Visibility.Collapsed;
        PanelAbout.Visibility = idx == 5 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BrowseLlama_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Executable (*.exe)|*.exe|All files (*.*)|*.*" };
        if (dlg.ShowDialog() == true) TxtLlamaPath.Text = dlg.FileName;
    }

    private void BrowseModel_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "GGUF Model (*.gguf)|*.gguf|All files (*.*)|*.*" };
        if (dlg.ShowDialog() == true) TxtModelPath.Text = dlg.FileName;
    }

    private void ExportLexicon_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "kotoflow_lexicon.json" };
        if (dlg.ShowDialog() == true)
        {
            _userLexicon.ExportTo(dlg.FileName);
            MessageBox.Show("词频数据已导出。", "KotoFlow", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ResetLexicon_Click(object sender, RoutedEventArgs e)
    {
        _userLexicon.Reset();
        RefreshLexiconAndSnippets();
    }

    private void AddSnippet_Click(object sender, RoutedEventArgs e)
    {
        var trigger = TxtTrigger.Text.Trim();
        var expansion = TxtExpansion.Text.Trim();
        var note = TxtNote.Text.Trim();
        if (string.IsNullOrEmpty(trigger) || string.IsNullOrEmpty(expansion)) return;

        _settings.Snippets.Add(new CustomSnippet(trigger, expansion, string.IsNullOrEmpty(note) ? "自定义" : note));
        TxtTrigger.Clear();
        TxtExpansion.Clear();
        TxtNote.Clear();
        RefreshLexiconAndSnippets();
    }

    private void RemoveSnippet_Click(object sender, RoutedEventArgs e)
    {
        var idx = LstSnippets.SelectedIndex;
        if (idx >= 0 && idx < _settings.Snippets.Count)
        {
            _settings.Snippets.RemoveAt(idx);
            RefreshLexiconAndSnippets();
        }
    }

    private void ReopenOnboarding_Click(object sender, RoutedEventArgs e)
    {
        OpenOnboardingRequested?.Invoke();
    }

    private void CloseOnly_Click(object sender, RoutedEventArgs e) => Close();

    private void SaveCloseBtn_Click(object sender, RoutedEventArgs e)
    {
        _settings.ShowFloatingBar = ChkShowFloatingBar.IsChecked == true;
        _settings.ShowTrayIcon = ChkShowTray.IsChecked == true;
        _settings.ShiftTapCyclesMode = ChkShiftTap.IsChecked == true;
        _settings.CapsLockSwitchesEnglish = ChkCapsLock.IsChecked == true;
        _settings.DefaultMode = (InputMode)Math.Max(0, CmbDefaultMode.SelectedIndex);

        _settings.ShowBilingualComparison = ChkBilingual.IsChecked == true;
        _settings.ShowFurigana = ChkFurigana.IsChecked == true;
        _settings.LiveConversion = ChkLiveConv.IsChecked == true;
        _settings.SmartPunctuation = ChkSmartPunct.IsChecked == true;
        _settings.AutoSpaceBetweenCjkAndLatin = ChkAutoSpace.IsChecked == true;
        _settings.EnableEmojiAndKaomoji = ChkEmoji.IsChecked == true;
        _settings.PreferredTone = (JapaneseTone)Math.Max(0, CmbPreferredTone.SelectedIndex);

        _settings.Theme = (ThemePreference)Math.Max(0, CmbTheme.SelectedIndex);
        _settings.Layout = (CandidateLayout)Math.Max(0, CmbLayout.SelectedIndex);
        _settings.AcrylicOpacity = SldOpacity.Value;
        _settings.FontSize = SldFontSize.Value;
        _settings.PageSize = (int)SldPageSize.Value;

        _settings.AiTier = (AiTier)Math.Max(0, CmbAiTier.SelectedIndex);
        _settings.MaxCpuThreads = (int)SldThreads.Value;
        _settings.IdleUnloadMinutes = (int)SldIdleMinutes.Value;
        _settings.LlamaCliPath = TxtLlamaPath.Text.Trim();
        _settings.LocalModelPath = TxtModelPath.Text.Trim();

        SettingsSaved?.Invoke(_settings);
        Close();
    }
}
