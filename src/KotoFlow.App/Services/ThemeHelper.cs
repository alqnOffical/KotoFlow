using System;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using KotoFlow.App.Native;
using KotoFlow.Core.Models;

namespace KotoFlow.App.Services;

public sealed record MacThemePalette(
    bool IsDark,
    GlassMaterial Material,
    Brush SurfaceBrush,
    Brush ElevatedSurfaceBrush,
    Brush GlassRimBrush,
    Brush TopSpecularBrush,
    SolidColorBrush PrimaryTextBrush,
    SolidColorBrush SecondaryTextBrush,
    SolidColorBrush AccentBrush,
    Brush SelectedRowBrush,
    SolidColorBrush TagBgBrush,
    SolidColorBrush TagTextBrush,
    SolidColorBrush DividerBrush
);

public static class ThemeHelper
{
    public static bool IsSystemDark()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            var val = key?.GetValue("AppsUseLightTheme");
            return val is int i && i == 0;
        }
        catch
        {
            return false;
        }
    }

    public static MacThemePalette ApplyToWindow(Window window, AppSettings settings)
    {
        var palette = Resolve(settings);
        Win32Interop.ApplyNativeGlassBackdrop(window, palette.IsDark, settings.Material == GlassMaterial.LiquidGlass);
        return palette;
    }

    public static MacThemePalette Resolve(AppSettings settings) =>
        Resolve(settings.Theme, settings.Material, settings.AcrylicOpacity);

    public static MacThemePalette Resolve(ThemePreference preference, GlassMaterial material, double opacity)
    {
        var isDark = preference switch
        {
            ThemePreference.Dark => true,
            ThemePreference.Light => false,
            _ => IsSystemDark()
        };

        var isLiquid = material == GlassMaterial.LiquidGlass;

        // Exact Glisse v1.0.2 CSS tokens:
        // Light: --lg-foreground #000000e0, --lg-muted #3c3c4399, --lg-glass #fff9, --lg-fill #08f
        // Dark:  --lg-foreground #fff, --lg-muted #ebebf599, --lg-glass #2828289e, --lg-fill #0091ff
        if (isDark)
        {
            return new MacThemePalette(
                IsDark: true,
                Material: material,
                SurfaceBrush: new SolidColorBrush(Color.FromArgb(isLiquid ? (byte)115 : (byte)158, 40, 40, 40)),
                ElevatedSurfaceBrush: new SolidColorBrush(Color.FromArgb(196, 36, 36, 40)),
                GlassRimBrush: new SolidColorBrush(Color.FromArgb(isLiquid ? (byte)64 : (byte)34, 255, 255, 255)),
                TopSpecularBrush: new LinearGradientBrush(
                    Color.FromArgb(isLiquid ? (byte)42 : (byte)14, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255),
                    90),
                PrimaryTextBrush: new SolidColorBrush(Color.FromRgb(255, 255, 255)),
                SecondaryTextBrush: new SolidColorBrush(Color.FromArgb(165, 235, 235, 245)),
                AccentBrush: new SolidColorBrush(Color.FromRgb(0, 145, 255)),
                SelectedRowBrush: new SolidColorBrush(Color.FromArgb(228, 0, 145, 255)),
                TagBgBrush: new SolidColorBrush(Color.FromArgb(37, 255, 255, 255)),
                TagTextBrush: new SolidColorBrush(Color.FromRgb(245, 246, 250)),
                DividerBrush: new SolidColorBrush(Color.FromArgb(41, 235, 235, 245))
            );
        }

        return new MacThemePalette(
            IsDark: false,
            Material: material,
            SurfaceBrush: new SolidColorBrush(Color.FromArgb(isLiquid ? (byte)125 : (byte)165, 255, 255, 255)),
            ElevatedSurfaceBrush: new SolidColorBrush(Color.FromArgb(215, 250, 250, 252)),
            GlassRimBrush: new SolidColorBrush(Color.FromArgb(isLiquid ? (byte)185 : (byte)65, 255, 255, 255)),
            TopSpecularBrush: new LinearGradientBrush(
                Color.FromArgb(isLiquid ? (byte)90 : (byte)30, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                90),
            PrimaryTextBrush: new SolidColorBrush(Color.FromArgb(224, 0, 0, 0)),
            SecondaryTextBrush: new SolidColorBrush(Color.FromArgb(153, 60, 60, 67)),
            AccentBrush: new SolidColorBrush(Color.FromRgb(0, 136, 255)),
            SelectedRowBrush: new SolidColorBrush(Color.FromArgb(232, 0, 136, 255)),
            TagBgBrush: new SolidColorBrush(Color.FromArgb(18, 0, 0, 0)),
            TagTextBrush: new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)),
            DividerBrush: new SolidColorBrush(Color.FromArgb(38, 60, 60, 67))
        );
    }
}
