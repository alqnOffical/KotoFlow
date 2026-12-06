using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using KotoFlow.App.Services;
using KotoFlow.Core.Engines;
using KotoFlow.Core.Models;

namespace KotoFlow.App.Views;

public partial class GrammarPopupWindow : Window
{
    private GrammarCheckResult? _result;
    private JapaneseTone _activeTone;
    private AppSettings? _settings;

    public event Action<string>? ReplaceRequested;

    public GrammarPopupWindow()
    {
        InitializeComponent();
    }

    public void ShowResult(GrammarCheckResult result, JapaneseTone initialTone, AppSettings settings, Point anchor)
    {
        _result = result;
        _activeTone = initialTone;
        _settings = settings;

        ApplyThemeAndRender();

        var area = SystemParameters.WorkArea;
        Left = Math.Min(Math.Max(area.Left + 4, anchor.X - 18), area.Right - Width - 8);
        Top = Math.Min(Math.Max(area.Top + 4, anchor.Y - 14), area.Bottom - 390);

        Show();
        Activate();
    }

    private void ApplyThemeAndRender()
    {
        if (_result is null || _settings is null) return;

        var palette = ThemeHelper.ApplyToWindow(this, _settings);
        CardBorder.Background = palette.SurfaceBrush;
        CardBorder.BorderBrush = palette.GlassRimBrush;
        TopSheen.Background = palette.TopSpecularBrush;
        TitleText.Foreground = palette.PrimaryTextBrush;

        EngineBadge.Background = palette.TagBgBrush;
        EngineBadgeText.Text = _result.UsedLocalAi ? "本地模型润色" : "零负担离线规则";
        EngineBadgeText.Foreground = palette.TagTextBrush;

        DiffCard.Background = palette.ElevatedSurfaceBrush;
        DiffCard.BorderBrush = palette.DividerBrush;
        DiffLabel.Foreground = palette.SecondaryTextBrush;
        ToneLabel.Foreground = palette.SecondaryTextBrush;
        HintText.Foreground = palette.SecondaryTextBrush;
        SegmentBg.Background = palette.TagBgBrush;

        var currentText = _activeTone switch
        {
            JapaneseTone.Casual => _result.CasualVersion,
            JapaneseTone.Business => _result.BusinessVersion,
            _ => _result.PoliteVersion
        };

        var diffSegments = OfflineGrammarChecker.BuildDiff(_result.OriginalText, currentText);
        DiffTextBlock.Inlines.Clear();
        foreach (var seg in diffSegments)
        {
            var run = new Run(seg.Text);
            switch (seg.Kind)
            {
                case DiffKind.Removed:
                    run.Foreground = new SolidColorBrush(Color.FromRgb(255, 69, 58));
                    run.TextDecorations = TextDecorations.Strikethrough;
                    break;
                case DiffKind.Added:
                    run.Foreground = new SolidColorBrush(Color.FromRgb(48, 209, 88));
                    run.FontWeight = FontWeights.SemiBold;
                    break;
                default:
                    run.Foreground = palette.PrimaryTextBrush;
                    break;
            }
            DiffTextBlock.Inlines.Add(run);
        }

        IssuesPanel.Children.Clear();
        if (_result.Issues.Count == 0)
        {
            IssuesPanel.Children.Add(new TextBlock
            {
                Text = "✓ 未发现明显语法或助词错误，可直接切换下方语气。",
                Foreground = new SolidColorBrush(Color.FromRgb(48, 209, 88)),
                FontSize = 12.5
            });
        }
        else
        {
            foreach (var issue in _result.Issues)
            {
                IssuesPanel.Children.Add(new TextBlock
                {
                    Text = $"• [{issue.Category}] 「{issue.OriginalFragment}」→「{issue.SuggestedFragment}」：{issue.ReasonZh}",
                    Foreground = palette.PrimaryTextBrush,
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 2.5, 0, 2.5)
                });
            }
        }

        StyleToneButton(PoliteBtn, _activeTone == JapaneseTone.Polite, palette);
        StyleToneButton(CasualBtn, _activeTone == JapaneseTone.Casual, palette);
        StyleToneButton(BusinessBtn, _activeTone == JapaneseTone.Business, palette);
        CopyBtn.Foreground = palette.PrimaryTextBrush;
    }

    private static void StyleToneButton(Button btn, bool active, MacThemePalette palette)
    {
        btn.Background = active ? palette.SelectedRowBrush : Brushes.Transparent;
        btn.Foreground = active ? Brushes.White : palette.PrimaryTextBrush;
        btn.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
    }

    private string GetSelectedText()
    {
        if (_result is null) return string.Empty;
        return _activeTone switch
        {
            JapaneseTone.Casual => _result.CasualVersion,
            JapaneseTone.Business => _result.BusinessVersion,
            _ => _result.PoliteVersion
        };
    }

    private void PoliteBtn_Click(object sender, RoutedEventArgs e) { _activeTone = JapaneseTone.Polite; ApplyThemeAndRender(); }
    private void CasualBtn_Click(object sender, RoutedEventArgs e) { _activeTone = JapaneseTone.Casual; ApplyThemeAndRender(); }
    private void BusinessBtn_Click(object sender, RoutedEventArgs e) { _activeTone = JapaneseTone.Business; ApplyThemeAndRender(); }

    private void CopyBtn_Click(object sender, RoutedEventArgs e)
    {
        var text = GetSelectedText();
        if (!string.IsNullOrEmpty(text)) Clipboard.SetText(text);
        Hide();
    }

    private void ReplaceBtn_Click(object sender, RoutedEventArgs e)
    {
        var text = GetSelectedText();
        Hide();
        if (!string.IsNullOrEmpty(text)) ReplaceRequested?.Invoke(text);
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Hide();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { Hide(); e.Handled = true; }
        else if (e.Key == Key.Enter) { ReplaceBtn_Click(sender, e); e.Handled = true; }
    }
}
