using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using KotoFlow.App.Native;
using KotoFlow.App.Services;
using KotoFlow.Core.Models;
using InputMode = KotoFlow.Core.Models.InputMode;

namespace KotoFlow.App.Views;

public partial class FloatingBarWindow : Window
{
    private bool _isDragging;
    private Point _dragStartScreen;
    private Point _windowStartPos;

    public event Action? CycleModeRequested;
    public event Action? CycleToneRequested;
    public event Action? ToggleBilingualRequested;
    public event Action? ToggleMaterialRequested;
    public event Action? GrammarCheckRequested;
    public event Action? OpenSettingsRequested;
    public event Action<double, double>? PositionChanged;

    private AppSettings? _lastSettings;
    private DateTime _lastRefractUtc = DateTime.MinValue;

    public FloatingBarWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) =>
        {
            Win32Interop.EnableCaptureExclusion(this);
            RefreshGlassSurface();
        };
    }

    public void UpdateState(InputMode mode, AppSettings settings)
    {
        _lastSettings = settings;
        var palette = ThemeHelper.Resolve(settings);

        PillBorder.Background = palette.SurfaceBrush;
        PillBorder.BorderBrush = palette.GlassRimBrush;
        Sep1.Background = palette.DividerBrush;

        if (IsVisible)
        {
            Dispatcher.BeginInvoke(RefreshGlassSurface, System.Windows.Threading.DispatcherPriority.Loaded);
        }

        ModeButton.Content = mode switch
        {
            InputMode.ZhToJa => "中 → 日",
            InputMode.Chinese => "拼 中文",
            InputMode.English => "EN",
            InputMode.Japanese => "あ 日語",
            _ => "中 → 日"
        };
        ModeButton.Background = palette.SelectedRowBrush;
        ModeButton.Foreground = Brushes.White;

        ToneButton.Content = settings.PreferredTone switch
        {
            JapaneseTone.Casual => "口语",
            JapaneseTone.Business => "商务",
            _ => "敬体"
        };
        ToneButton.Background = palette.TagBgBrush;
        ToneButton.Foreground = palette.TagTextBrush;
        ToneButton.Visibility = mode == InputMode.ZhToJa ? Visibility.Visible : Visibility.Collapsed;

        BilingualButton.Content = settings.ShowBilingualComparison ? "对照" : "单语";
        BilingualButton.Background = settings.ShowBilingualComparison ? palette.TagBgBrush : Brushes.Transparent;
        BilingualButton.Foreground = settings.ShowBilingualComparison ? palette.TagTextBrush : palette.SecondaryTextBrush;

        GrammarButton.Background = Brushes.Transparent;
        GrammarButton.Foreground = palette.PrimaryTextBrush;

        MaterialButton.Content = settings.Material == GlassMaterial.LiquidGlass ? "💧" : "❄";
        MaterialButton.ToolTip = settings.Material == GlassMaterial.LiquidGlass
            ? "当前：液态玻璃（点击切换毛玻璃）"
            : "当前：毛玻璃（点击切换液态玻璃）";
        MaterialButton.Foreground = palette.SecondaryTextBrush;

        SettingsButton.Foreground = palette.SecondaryTextBrush;
    }

    public void RestorePosition(double left, double top)
    {
        if (left >= 0 && top >= 0)
        {
            Left = left;
            Top = top;
        }
        else
        {
            var area = SystemParameters.WorkArea;
            Left = area.Right - 420;
            Top = area.Bottom - 92;
        }
    }

    private void PillBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isDragging = true;
        _dragStartScreen = PointToScreen(e.GetPosition(this));
        _windowStartPos = new Point(Left, Top);
        PillBorder.CaptureMouse();
    }

    private void PillBorder_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging) return;
        var current = PointToScreen(e.GetPosition(this));
        Left = _windowStartPos.X + (current.X - _dragStartScreen.X);
        Top = _windowStartPos.Y + (current.Y - _dragStartScreen.Y);

        if ((DateTime.UtcNow - _lastRefractUtc).TotalMilliseconds >= 33)
        {
            _lastRefractUtc = DateTime.UtcNow;
            RefreshGlassSurface();
        }
    }

    private void PillBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging) return;
        _isDragging = false;
        PillBorder.ReleaseMouseCapture();
        RefreshGlassSurface();
        PositionChanged?.Invoke(Left, Top);
    }

    private void RefreshGlassSurface()
    {
        if (_lastSettings is null || !IsVisible) return;
        var isDark = ThemeHelper.Resolve(_lastSettings).IsDark;
        var brush = LiquidGlassRenderer.CaptureAndRender(
            this, 23, isDark, _lastSettings.Material, _lastSettings.AcrylicOpacity);
        if (brush is not null)
        {
            PillBorder.Background = brush;
        }
    }

    private void ModeButton_Click(object sender, RoutedEventArgs e) => CycleModeRequested?.Invoke();
    private void ToneButton_Click(object sender, RoutedEventArgs e) => CycleToneRequested?.Invoke();
    private void BilingualButton_Click(object sender, RoutedEventArgs e) => ToggleBilingualRequested?.Invoke();
    private void MaterialButton_Click(object sender, RoutedEventArgs e) => ToggleMaterialRequested?.Invoke();
    private void GrammarButton_Click(object sender, RoutedEventArgs e) => GrammarCheckRequested?.Invoke();
    private void SettingsButton_Click(object sender, RoutedEventArgs e) => OpenSettingsRequested?.Invoke();
}
