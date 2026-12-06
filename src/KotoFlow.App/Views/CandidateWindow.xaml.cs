using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using KotoFlow.App.Native;
using KotoFlow.App.Services;
using KotoFlow.Core.Models;
using InputMode = KotoFlow.Core.Models.InputMode;

namespace KotoFlow.App.Views;

public partial class CandidateWindow : Window
{
    private AppSettings? _lastSettings;
    public event Action<int>? CandidateClicked;

    public CandidateWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => Win32Interop.EnableCaptureExclusion(this);
    }

    public void Render(
        string formattedPreedit,
        IReadOnlyList<CandidateItem> pageItems,
        int selectedIndexInPage,
        int currentPage,
        int totalPages,
        InputMode mode,
        AppSettings settings,
        Point anchorScreen)
    {
        _lastSettings = settings;
        var palette = ThemeHelper.Resolve(settings);
        var fontFamily = new FontFamily(settings.FontFamily);

        CardBorder.Background = palette.SurfaceBrush;
        CardBorder.BorderBrush = palette.GlassRimBrush;
        Divider.Background = palette.DividerBrush;

        ModePill.Background = palette.TagBgBrush;
        ModeBadge.Text = mode switch
        {
            InputMode.ZhToJa => "中 → 日",
            InputMode.Chinese => "拼",
            InputMode.English => "EN",
            InputMode.Japanese => "あ",
            _ => "中 → 日"
        };
        ModeBadge.Foreground = palette.TagTextBrush;

        PreeditText.Text = formattedPreedit;
        PreeditText.Foreground = palette.PrimaryTextBrush;
        PreeditText.FontFamily = fontFamily;

        LivePreviewText.Text = settings.LiveConversion && mode == InputMode.ZhToJa && pageItems.Count > 0
            ? $"→ {pageItems[0].Text}"
            : string.Empty;
        LivePreviewText.Foreground = palette.SecondaryTextBrush;
        LivePreviewText.FontFamily = fontFamily;

        PageText.Text = totalPages > 1 ? $"{currentPage + 1}/{totalPages}" : string.Empty;
        PageText.Foreground = palette.SecondaryTextBrush;

        CandidatesPanel.Orientation = settings.Layout == CandidateLayout.Horizontal
            ? Orientation.Horizontal
            : Orientation.Vertical;
        CandidatesPanel.Children.Clear();

        var isMinimalChinese = mode == InputMode.Chinese;

        for (var i = 0; i < pageItems.Count; i++)
        {
            var item = pageItems[i];
            var isSelected = i == selectedIndexInPage;
            var indexCapture = i;

            var rowBorder = new Border
            {
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(9, 5, 10, 5),
                Margin = settings.Layout == CandidateLayout.Horizontal
                    ? new Thickness(0, 0, 6, 0)
                    : new Thickness(0, 1.5, 0, 1.5),
                Background = isSelected ? palette.SelectedRowBrush : Brushes.Transparent,
                Cursor = Cursors.Hand
            };
            rowBorder.MouseLeftButtonUp += (_, _) => CandidateClicked?.Invoke(indexCapture);

            var rowStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            rowStack.Children.Add(new TextBlock
            {
                Text = $"{i + 1}",
                FontSize = Math.Max(11, settings.FontSize - 2.5),
                FontWeight = FontWeights.Medium,
                Foreground = isSelected ? new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)) : palette.SecondaryTextBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 9, 0)
            });

            rowStack.Children.Add(new TextBlock
            {
                Text = item.Text,
                FontSize = settings.FontSize,
                FontFamily = fontFamily,
                FontWeight = isSelected ? FontWeights.SemiBold : FontWeights.Normal,
                Foreground = isSelected ? Brushes.White : palette.PrimaryTextBrush,
                VerticalAlignment = VerticalAlignment.Center
            });

            // Keep native Chinese mode crisp & minimal like macOS Pinyin; show rich bilingual details in Zh->Ja / Japanese modes
            if (!isMinimalChinese)
            {
                if (settings.ShowFurigana && !string.IsNullOrWhiteSpace(item.Reading) && item.Reading != item.Text)
                {
                    rowStack.Children.Add(new TextBlock
                    {
                        Text = item.Reading,
                        FontSize = Math.Max(11, settings.FontSize - 3),
                        FontFamily = fontFamily,
                        Foreground = isSelected ? new SolidColorBrush(Color.FromArgb(225, 255, 255, 255)) : palette.SecondaryTextBrush,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(7, 1, 0, 0)
                    });
                }

                if (settings.ShowBilingualComparison && !string.IsNullOrWhiteSpace(item.Meaning))
                {
                    rowStack.Children.Add(new TextBlock
                    {
                        Text = $"· {item.Meaning}",
                        FontSize = Math.Max(11, settings.FontSize - 2.5),
                        FontFamily = fontFamily,
                        Foreground = isSelected ? new SolidColorBrush(Color.FromArgb(238, 255, 255, 255)) : palette.SecondaryTextBrush,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(7, 1, 0, 0)
                    });
                }

                if (!string.IsNullOrWhiteSpace(item.ToneTag))
                {
                    rowStack.Children.Add(new Border
                    {
                        CornerRadius = new CornerRadius(6),
                        Padding = new Thickness(5.5, 1.5, 5.5, 1.5),
                        Margin = new Thickness(8, 0, 0, 0),
                        Background = isSelected
                            ? new SolidColorBrush(Color.FromArgb(55, 255, 255, 255))
                            : palette.TagBgBrush,
                        VerticalAlignment = VerticalAlignment.Center,
                        Child = new TextBlock
                        {
                            Text = item.ToneTag,
                            FontSize = 10.5,
                            FontWeight = FontWeights.Medium,
                            Foreground = isSelected ? Brushes.White : palette.TagTextBrush
                        }
                    });
                }
            }
            else if (item.Source is "Snippet" or "Emoji" or "MixedEn")
            {
                rowStack.Children.Add(new TextBlock
                {
                    Text = item.Meaning,
                    FontSize = Math.Max(11, settings.FontSize - 3),
                    Foreground = isSelected ? new SolidColorBrush(Color.FromArgb(225, 255, 255, 255)) : palette.SecondaryTextBrush,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 1, 0, 0)
                });
            }

            rowBorder.Child = rowStack;
            CandidatesPanel.Children.Add(rowBorder);
        }

        var area = SystemParameters.WorkArea;
        Left = Math.Min(Math.Max(area.Left - 6, anchorScreen.X - 14), area.Right - 440);
        Top = Math.Min(Math.Max(area.Top - 6, anchorScreen.Y - 10), area.Bottom - 280);

        if (!IsVisible)
        {
            Show();
            Win32Interop.EnableCaptureExclusion(this);
        }

        Dispatcher.BeginInvoke(() =>
        {
            if (!IsVisible || _lastSettings is null) return;
            var brush = LiquidGlassRenderer.CaptureAndRender(
                this, 18, palette.IsDark, _lastSettings.Material, _lastSettings.AcrylicOpacity);
            if (brush is not null)
            {
                CardBorder.Background = brush;
            }
        }, System.Windows.Threading.DispatcherPriority.Loaded);
    }
}
