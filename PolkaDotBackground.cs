using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI;


public static class PolkaDotBackground
{
    private static readonly Color BgCream = ColorTranslator.FromHtml("#FFFEFA");
    private static Image? _cachedBgImage;
    private static bool _checkedFile;

  
    public static void Apply(Control control)
    {
        control.BackColor = BgCream;
        control.Paint -= OnControlPaint;
        control.Paint += OnControlPaint;
        control.Invalidate();
    }

    private static void OnControlPaint(object? sender, PaintEventArgs e)
    {
        if (sender is Control c)
            Draw(e.Graphics, c.ClientRectangle);
    }


    public static void Draw(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BgCream);

        var img = TryLoadCustomBackground();
        if (img != null)
        {
            g.DrawImage(img, bounds);
            return;
        }

        // 1. Subtle oversized translucent paw prints (matching Figma design)
        using (var grayPawBrush = new SolidBrush(Color.FromArgb(42, 130, 126, 118)))
        using (var creamPawBrush = new SolidBrush(Color.FromArgb(52, 232, 214, 170)))
        {
            DrawPawPrint(g, grayPawBrush,  bounds.Width * 0.19f, bounds.Height * 0.16f, 118, -22f);
            DrawPawPrint(g, grayPawBrush,  bounds.Width * 0.78f, bounds.Height * 0.11f, 128,  18f);
            DrawPawPrint(g, creamPawBrush, bounds.Width * 0.83f, bounds.Height * 0.45f, 135, -14f);
            DrawPawPrint(g, grayPawBrush,  bounds.Width * 0.11f, bounds.Height * 0.80f, 124,  28f);
            DrawPawPrint(g, creamPawBrush, bounds.Width * 0.51f, bounds.Height * 0.88f, 112, -18f);
            DrawPawPrint(g, grayPawBrush,  bounds.Width * 0.84f, bounds.Height * 0.83f, 120,  16f);
        }

        // 2. Alternating olive (#737955) & warm-yellow (#E2B231) polka-dot grid
        const int spacingX = 64;
        const int spacingY = 58;
        const float dotSize = 6.5f;

        using var oliveDot = new SolidBrush(Color.FromArgb(165, 115, 121, 85));
        using var goldDot  = new SolidBrush(Color.FromArgb(205, 226, 178, 49));

        int row = 0;
        for (int y = 14; y < bounds.Bottom + spacingY; y += spacingY)
        {
            int offsetX = (row % 2 == 1) ? spacingX / 2 : 0;
            int col = 0;
            for (int x = 14 + offsetX; x < bounds.Right + spacingX; x += spacingX)
            {
                Brush b = ((row + col) % 2 == 0) ? oliveDot : goldDot;
                g.FillEllipse(b, x - dotSize / 2f, y - dotSize / 2f, dotSize, dotSize);
                col++;
            }
            row++;
        }
    }

    private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float size, float angleDeg)
    {
        var state = g.Save();
        g.TranslateTransform(cx, cy);
        g.RotateTransform(angleDeg);

        float s = size / 100f;
        // Main pad
        g.FillEllipse(brush, -26 * s, -4 * s, 52 * s, 42 * s);
        // 4 toes
        g.FillEllipse(brush, -36 * s, -28 * s, 19 * s, 26 * s);
        g.FillEllipse(brush, -17 * s, -44 * s, 20 * s, 27 * s);
        g.FillEllipse(brush,   4 * s, -44 * s, 20 * s, 27 * s);
        g.FillEllipse(brush,  21 * s, -26 * s, 19 * s, 25 * s);

        g.Restore(state);
    }

    private static Image? TryLoadCustomBackground()
    {
        if (_checkedFile) return _cachedBgImage;
        _checkedFile = true;

        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "bg_polkadots.png");
        if (!File.Exists(path)) return null;

        try
        {
            using var fs = File.OpenRead(path);
            using var img = Image.FromStream(fs);
            _cachedBgImage = new Bitmap(img);
        }
        catch
        {
            _cachedBgImage = null;
        }
        return _cachedBgImage;
    }
}