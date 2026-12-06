using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using KotoFlow.Core.Models;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace KotoFlow.App.Services;

/// <summary>
/// Direct C# port of 0kzh/glisse (v1.0.2) physical Liquid Glass optics:
/// - 256-sample Squircle Bezel LUT computed via Snell's Law (IOR = 1.5)
/// - Chromatic dispersion along the curved bezel
/// - 30-degree directional rimShine & specular edge glow
/// - Frosted Glass fallback with soft Gaussian-like diffusion
/// </summary>
public static class LiquidGlassRenderer
{
    private static readonly float[] GlisseBezelLut = BuildGlisseBezelLut();

    private static float[] BuildGlisseBezelLut()
    {
        var samples = new float[256];
        var most = 0f;

        for (var i = 0; i < samples.Length; i++)
        {
            var t = MathF.Max(0.004f, i / (float)(samples.Length - 1));
            var surface = MathF.Pow(1f - MathF.Pow(1f - t, 4f), 0.25f);
            var incident = MathF.Atan(MathF.Pow(1f - t, 3f) / MathF.Pow(surface, 3f));
            var refracted = MathF.Asin(MathF.Sin(incident) / 1.5f);
            samples[i] = MathF.Tan(incident - refracted) * (0.6f + surface);
            most = MathF.Max(most, samples[i]);
        }

        if (most > 0f)
        {
            for (var i = 0; i < samples.Length; i++)
            {
                samples[i] /= most;
            }
        }
        return samples;
    }

    private static float SampleBezel(float t)
    {
        var clamped = Math.Clamp(t, 0f, 1f);
        var idx = clamped * (GlisseBezelLut.Length - 1);
        var lo = (int)idx;
        var hi = Math.Min(lo + 1, GlisseBezelLut.Length - 1);
        var frac = idx - lo;
        return GlisseBezelLut[lo] * (1f - frac) + GlisseBezelLut[hi] * frac;
    }

    public static ImageBrush? CaptureAndRender(
        Window window,
        double cornerRadius,
        bool isDark,
        GlassMaterial material,
        double opacity)
    {
        if (!window.IsVisible || window.ActualWidth < 16 || window.ActualHeight < 16)
        {
            return null;
        }

        try
        {
            var source = PresentationSource.FromVisual(window);
            var dpiX = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
            var dpiY = source?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;

            var physX = (int)Math.Round(window.Left * dpiX);
            var physY = (int)Math.Round(window.Top * dpiY);
            var physW = Math.Clamp((int)Math.Round(window.ActualWidth * dpiX), 16, 1200);
            var physH = Math.Clamp((int)Math.Round(window.ActualHeight * dpiY), 16, 900);

            var scale = (physW * physH > 90000) ? 0.5 : 1.0;
            var w = Math.Max(16, (int)(physW * scale));
            var h = Math.Max(16, (int)(physH * scale));
            var r = (float)(cornerRadius * dpiX * scale);

            using var screenBmp = new Bitmap(physW, physH, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(screenBmp))
            {
                g.CopyFromScreen(physX, physY, 0, 0, new System.Drawing.Size(physW, physH), CopyPixelOperation.SourceCopy);
            }

            using var workBmp = scale < 0.99
                ? new Bitmap(screenBmp, new System.Drawing.Size(w, h))
                : new Bitmap(screenBmp);

            var srcBytes = LockAndReadBytes(workBmp, out var stride);
            byte[] finalBytes;

            if (material == GlassMaterial.FrostedGlass)
            {
                var pass1 = FastBoxBlur(srcBytes, w, h, stride, radius: 6);
                var pass2 = FastBoxBlur(pass1, w, h, stride, radius: 4);
                finalBytes = ApplyFrostedWithDirectionalRim(pass2, w, h, stride, r, isDark, opacity);
            }
            else
            {
                var soft = FastBoxBlur(srcBytes, w, h, stride, radius: 2);
                finalBytes = ApplyGlisseLiquidGlass(soft, srcBytes, w, h, stride, r, isDark, opacity);
            }

            var wb = new WriteableBitmap(w, h, 96 * scale, 96 * scale, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, w, h), finalBytes, stride, 0);
            wb.Freeze();

            var brush = new ImageBrush(wb) { Stretch = Stretch.Fill };
            brush.Freeze();
            return brush;
        }
        catch
        {
            return null;
        }
    }

    private static byte[] LockAndReadBytes(Bitmap bmp, out int stride)
    {
        var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
        var data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            stride = data.Stride;
            var bytes = new byte[stride * bmp.Height];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
            return bytes;
        }
        finally
        {
            bmp.UnlockBits(data);
        }
    }

    private static byte[] FastBoxBlur(byte[] src, int w, int h, int stride, int radius)
    {
        var temp = new byte[src.Length];
        var dst = new byte[src.Length];
        var div = radius * 2 + 1;

        for (var y = 0; y < h; y++)
        {
            var row = y * stride;
            for (var x = 0; x < w; x++)
            {
                int b = 0, g = 0, r = 0;
                for (var k = -radius; k <= radius; k++)
                {
                    var sx = Math.Clamp(x + k, 0, w - 1);
                    var idx = row + sx * 4;
                    b += src[idx];
                    g += src[idx + 1];
                    r += src[idx + 2];
                }
                var outIdx = row + x * 4;
                temp[outIdx] = (byte)(b / div);
                temp[outIdx + 1] = (byte)(g / div);
                temp[outIdx + 2] = (byte)(r / div);
                temp[outIdx + 3] = 255;
            }
        }

        for (var y = 0; y < h; y++)
        {
            var row = y * stride;
            for (var x = 0; x < w; x++)
            {
                int b = 0, g = 0, r = 0;
                for (var k = -radius; k <= radius; k++)
                {
                    var sy = Math.Clamp(y + k, 0, h - 1);
                    var idx = sy * stride + x * 4;
                    b += temp[idx];
                    g += temp[idx + 1];
                    r += temp[idx + 2];
                }
                var outIdx = row + x * 4;
                dst[outIdx] = (byte)(b / div);
                dst[outIdx + 1] = (byte)(g / div);
                dst[outIdx + 2] = (byte)(r / div);
                dst[outIdx + 3] = 255;
            }
        }

        return dst;
    }

    private static byte[] ApplyFrostedWithDirectionalRim(
        byte[] blurred,
        int w,
        int h,
        int stride,
        float radius,
        bool isDark,
        double opacity)
    {
        var dst = new byte[blurred.Length];
        var halfW = w * 0.5f;
        var halfH = h * 0.5f;
        var r = Math.Min(radius, Math.Min(halfW, halfH) - 1f);

        // Glisse --lg-glass tokens: light=#ffffff99, dark=#2828289e
        var tintAlpha = isDark
            ? (float)Math.Clamp(0.46 + (opacity - 0.62) * 0.42, 0.38, 0.72)
            : (float)Math.Clamp(0.54 + (opacity - 0.62) * 0.40, 0.44, 0.78);
        var tintR = isDark ? 40f : 252f;
        var tintG = isDark ? 40f : 252f;
        var tintB = isDark ? 40f : 254f;

        // 30-degree light vector matching Glisse LIGHT/DARK constants
        const float lightX = -0.866f;
        const float lightY = -0.500f;

        for (var y = 0; y < h; y++)
        {
            var py = y - halfH + 0.5f;
            var row = y * stride;

            for (var x = 0; x < w; x++)
            {
                var px = x - halfW + 0.5f;
                var dist = RoundedBoxSdfWithNormal(px, py, halfW, halfH, r, out var nx, out var ny);
                var idx = row + x * 4;

                if (dist < 0f)
                {
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = dst[idx + 3] = 0;
                    continue;
                }

                var bVal = blurred[idx] * (1f - tintAlpha) + tintB * tintAlpha;
                var gVal = blurred[idx + 1] * (1f - tintAlpha) + tintG * tintAlpha;
                var rVal = blurred[idx + 2] * (1f - tintAlpha) + tintR * tintAlpha;

                // Subtle directional rim shine
                var dir = MathF.Max(0f, nx * lightX + ny * lightY);
                var rim = dist < 1.8f ? (1f - dist / 1.8f) * (18f + dir * (isDark ? 38f : 52f)) : 0f;

                dst[idx] = (byte)Math.Clamp(bVal + rim, 0, 255);
                dst[idx + 1] = (byte)Math.Clamp(gVal + rim, 0, 255);
                dst[idx + 2] = (byte)Math.Clamp(rVal + rim, 0, 255);
                dst[idx + 3] = 255;
            }
        }

        return dst;
    }

    private static byte[] ApplyGlisseLiquidGlass(
        byte[] soft,
        byte[] crisp,
        int w,
        int h,
        int stride,
        float radius,
        bool isDark,
        double opacity)
    {
        var dst = new byte[soft.Length];
        var halfW = w * 0.5f;
        var halfH = h * 0.5f;
        var r = Math.Min(radius, Math.Min(halfW, halfH) - 1f);

        // Glisse bezel depth scaled to component size
        var bezel = Math.Clamp(Math.Min(w, h) * 0.42f, 11f, 24f);
        var refractionScale = 22.0f;
        var dispersion = 2.8f;

        // Glisse --lg-glass-clear / --lg-glass adaptive tint
        var tintAlpha = isDark
            ? (float)Math.Clamp(0.20 + (opacity - 0.62) * 0.25, 0.14, 0.36)
            : (float)Math.Clamp(0.28 + (opacity - 0.62) * 0.28, 0.20, 0.48);
        var tintR = isDark ? 36f : 250f;
        var tintG = isDark ? 38f : 252f;
        var tintB = isDark ? 44f : 255f;

        const float lightX = -0.866f; // cos(30 deg)
        const float lightY = -0.500f; // sin(30 deg)

        for (var y = 0; y < h; y++)
        {
            var py = y - halfH + 0.5f;
            var row = y * stride;

            for (var x = 0; x < w; x++)
            {
                var px = x - halfW + 0.5f;
                var dist = RoundedBoxSdfWithNormal(px, py, halfW, halfH, r, out var nx, out var ny);

                var idx = row + x * 4;
                if (dist < 0f)
                {
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = dst[idx + 3] = 0;
                    continue;
                }

                // t = 0 at outer rim, 1 at inner flat plateau (matches Glisse BEZEL LUT)
                var t = Math.Clamp(dist / bezel, 0f, 1f);
                var bezelStrength = SampleBezel(t);
                var bend = bezelStrength * refractionScale;

                var sxG = Math.Clamp((int)(x + nx * bend), 0, w - 1);
                var syG = Math.Clamp((int)(y + ny * bend), 0, h - 1);

                float bVal, gVal, rVal;
                if (bezelStrength > 0.05f)
                {
                    var disp = bezelStrength * dispersion;
                    var sxR = Math.Clamp((int)(x + nx * (bend + disp)), 0, w - 1);
                    var syR = Math.Clamp((int)(y + ny * (bend + disp)), 0, h - 1);
                    var sxB = Math.Clamp((int)(x + nx * (bend - disp)), 0, w - 1);
                    var syB = Math.Clamp((int)(y + ny * (bend - disp)), 0, h - 1);

                    var iR = syR * stride + sxR * 4;
                    var iG = syG * stride + sxG * 4;
                    var iB = syB * stride + sxB * 4;

                    // Keep refracted bezel vivid and sharp like Glisse
                    rVal = soft[iR + 2] * 0.35f + crisp[iR + 2] * 0.65f;
                    gVal = soft[iG + 1] * 0.35f + crisp[iG + 1] * 0.65f;
                    bVal = soft[iB] * 0.35f + crisp[iB] * 0.65f;
                }
                else
                {
                    var iG = syG * stride + sxG * 4;
                    rVal = soft[iG + 2] * 0.72f + crisp[iG + 2] * 0.28f;
                    gVal = soft[iG + 1] * 0.72f + crisp[iG + 1] * 0.28f;
                    bVal = soft[iG] * 0.72f + crisp[iG] * 0.28f;
                }

                rVal = rVal * (1f - tintAlpha) + tintR * tintAlpha;
                gVal = gVal * (1f - tintAlpha) + tintG * tintAlpha;
                bVal = bVal * (1f - tintAlpha) + tintB * tintAlpha;

                // Glisse directional rimShine (30-degree specular + bottom-right counter-bounce)
                var dirPrimary = MathF.Max(0f, nx * lightX + ny * lightY);
                var dirBounce = MathF.Max(0f, -(nx * lightX + ny * lightY)) * 0.45f;
                var dirFactor = dirPrimary + dirBounce;

                var edgeSpec = dist < 2.2f
                    ? MathF.Pow(1f - dist / 2.2f, 1.3f) * (28f + dirFactor * (isDark ? 95f : 140f))
                    : 0f;
                var rimGlow = dist < 9.0f
                    ? MathF.Pow(1f - dist / 9.0f, 2.0f) * dirFactor * (isDark ? 24f : 38f)
                    : 0f;

                var boost = edgeSpec + rimGlow;
                dst[idx] = (byte)Math.Clamp(bVal + boost, 0, 255);
                dst[idx + 1] = (byte)Math.Clamp(gVal + boost, 0, 255);
                dst[idx + 2] = (byte)Math.Clamp(rVal + boost, 0, 255);
                dst[idx + 3] = 255;
            }
        }

        return dst;
    }

    private static float RoundedBoxSdfWithNormal(
        float px, float py, float halfW, float halfH, float r, out float nx, out float ny)
    {
        var qx = Math.Abs(px) - (halfW - r);
        var qy = Math.Abs(py) - (halfH - r);

        if (qx > 0 && qy > 0)
        {
            var len = MathF.Sqrt(qx * qx + qy * qy);
            var inv = len > 0.001f ? 1f / len : 0f;
            nx = -MathF.Sign(px) * qx * inv;
            ny = -MathF.Sign(py) * qy * inv;
            return r - len;
        }

        if (qx > qy)
        {
            nx = -MathF.Sign(px);
            ny = 0f;
        }
        else
        {
            nx = 0f;
            ny = -MathF.Sign(py);
        }
        return r - MathF.Max(qx, qy);
    }
}
