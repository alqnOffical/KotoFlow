using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using KotoFlow.Core.Models;
using Microsoft.Win32;

namespace KotoFlow.App.Services;

/// <summary>
/// Dynamically renders a crisp Windows-IME-style language indicator icon ("日" / "中" / "EN" / "あ")
/// directly into the Windows taskbar notification area, adapting to dark/light taskbar themes.
/// </summary>
public static class TaskbarIndicator
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    public static bool IsTaskbarDark()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            var val = key?.GetValue("SystemUsesLightTheme");
            return val is not int i || i == 0;
        }
        catch
        {
            return true;
        }
    }

    public static Icon CreateModeIcon(InputMode mode)
    {
        var darkTaskbar = IsTaskbarDark();
        var text = mode switch
        {
            InputMode.ZhToJa => "日",
            InputMode.Chinese => "中",
            InputMode.English => "EN",
            InputMode.Japanese => "あ",
            _ => "日"
        };

        using var bmp = new Bitmap(32, 32, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.Transparent);

        // Subtle rounded badge background matching Windows 11 system tray style
        var bgColor = darkTaskbar
            ? Color.FromArgb(46, 255, 255, 255)
            : Color.FromArgb(30, 0, 0, 0);
        var borderColor = darkTaskbar
            ? Color.FromArgb(72, 255, 255, 255)
            : Color.FromArgb(50, 0, 0, 0);

        using var path = new GraphicsPath();
        const float r = 7f;
        path.AddArc(2, 2, r * 2, r * 2, 180, 90);
        path.AddArc(30 - r * 2, 2, r * 2, r * 2, 270, 90);
        path.AddArc(30 - r * 2, 30 - r * 2, r * 2, r * 2, 0, 90);
        path.AddArc(2, 30 - r * 2, r * 2, r * 2, 90, 90);
        path.CloseFigure();

        using var bgBrush = new SolidBrush(bgColor);
        using var rimPen = new Pen(borderColor, 1f);
        g.FillPath(bgBrush, path);
        g.DrawPath(rimPen, path);

        // Crisp glyph
        var fgColor = darkTaskbar ? Color.White : Color.FromArgb(24, 24, 28);
        var fontSize = mode == InputMode.English ? 13.5f : 17.5f;
        using var font = new Font("Microsoft YaHei UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
        using var fgBrush = new SolidBrush(fgColor);
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(text, font, fgBrush, new RectangleF(0, 1, 32, 31), sf);

        // Small Apple-blue indicator dot in top-right when Zh->Ja bilingual translation is active
        if (mode == InputMode.ZhToJa)
        {
            using var dotBrush = new SolidBrush(Color.FromArgb(255, 0, 145, 255));
            g.FillEllipse(dotBrush, 23f, 4f, 6f, 6f);
        }

        var hIcon = bmp.GetHicon();
        try
        {
            // Clone so we can safely destroy the native HICON handle
            using var tempIcon = Icon.FromHandle(hIcon);
            return (Icon)tempIcon.Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }
}
