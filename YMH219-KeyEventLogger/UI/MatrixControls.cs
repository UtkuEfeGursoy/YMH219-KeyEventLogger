#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger.UI;

/// <summary>
/// Dark Cyber Matrix split-terminal renk paleti ve yardımcıları.
/// </summary>
public static class MatrixTheme
{
    public static readonly Color MatrixBg = Color.FromArgb(11, 15, 25);        // #0B0F19
    public static readonly Color MatrixRowAlt = Color.FromArgb(15, 21, 35);    // #0F1523
    public static readonly Color RailBg = Color.FromArgb(17, 24, 39);          // #111827
    public static readonly Color CardBg = Color.FromArgb(26, 34, 52);          // #1A2234
    public static readonly Color CardBorder = Color.FromArgb(40, 53, 72);      // #283548
    public static readonly Color InputBg = Color.FromArgb(15, 23, 42);         // #0F172A
    public static readonly Color InputBorder = Color.FromArgb(51, 65, 85);     // #334155

    public static readonly Color Cyan = Color.FromArgb(6, 182, 212);           // #06B6D4
    public static readonly Color CyanSoft = Color.FromArgb(22, 78, 99);
    public static readonly Color CyanBright = Color.FromArgb(103, 232, 249);

    public static readonly Color Violet = Color.FromArgb(139, 92, 246);        // #8B5CF6
    public static readonly Color VioletSoft = Color.FromArgb(59, 36, 108);
    public static readonly Color VioletBright = Color.FromArgb(196, 181, 253);

    public static readonly Color Amber = Color.FromArgb(245, 158, 11);         // #F59E0B
    public static readonly Color AmberSoft = Color.FromArgb(84, 52, 18);
    public static readonly Color AmberBright = Color.FromArgb(252, 211, 77);

    public static readonly Color Emerald = Color.FromArgb(16, 185, 129);       // #10B981
    public static readonly Color EmeraldSoft = Color.FromArgb(17, 72, 54);
    public static readonly Color Rose = Color.FromArgb(244, 63, 94);           // #F43F5E
    public static readonly Color RoseSoft = Color.FromArgb(88, 28, 46);

    public static readonly Color TextBright = Color.FromArgb(248, 250, 252);   // #F8FAFC
    public static readonly Color TextDim = Color.FromArgb(148, 163, 184);      // #94A3B8
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);    // #64748B

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public enum MatrixVariant
{
    Cyan,
    Emerald,
    Rose,
    Secondary,
    Ghost
}

public enum MatrixGlyph
{
    None,
    Play,
    Stop,
    Export,
    Trash,
    Filter,
    Refresh
}

public class MatrixButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public MatrixVariant Variant { get; set; } = MatrixVariant.Secondary;
    public MatrixGlyph Glyph { get; set; } = MatrixGlyph.None;

    public MatrixButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(116, 36);
        Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? MatrixTheme.RailBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            MatrixVariant.Cyan => (MatrixTheme.Cyan, Color.FromArgb(34, 211, 238), MatrixTheme.Cyan, Color.FromArgb(9, 14, 24)),
            MatrixVariant.Emerald => (MatrixTheme.Emerald, Color.FromArgb(52, 211, 153), MatrixTheme.Emerald, Color.FromArgb(9, 14, 24)),
            MatrixVariant.Rose => (MatrixTheme.RoseSoft, Color.FromArgb(120, 32, 54), MatrixTheme.Rose, Color.FromArgb(254, 205, 211)),
            MatrixVariant.Ghost => (MatrixTheme.MatrixBg, MatrixTheme.CardBg, MatrixTheme.CardBorder, MatrixTheme.TextDim),
            _ => (MatrixTheme.CardBg, Color.FromArgb(36, 47, 72), MatrixTheme.InputBorder, MatrixTheme.TextBright)
        };

        Color actualBg = !Enabled ? Color.FromArgb(20, 26, 40) : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? MatrixTheme.CardBorder : border;
        Color actualFg = !Enabled ? MatrixTheme.TextMuted : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = MatrixTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1.2f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        int padLeft = 10;
        if (Glyph != MatrixGlyph.None)
        {
            DrawGlyph(g, Glyph, new Rectangle(padLeft, (Height - 14) / 2, 14, 14), actualFg);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(padLeft + 18, 0, Width - padLeft - 24, Height), actualFg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, actualFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static void DrawGlyph(Graphics g, MatrixGlyph glyph, Rectangle r, Color col)
    {
        using Pen p = new(col, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush b = new(col);
        int x = r.X, y = r.Y, w = r.Width, h = r.Height;

        switch (glyph)
        {
            case MatrixGlyph.Play:
                g.FillPolygon(b, new[] { new PointF(x + 3, y + 2), new PointF(x + w - 2, y + h / 2f), new PointF(x + 3, y + h - 2) });
                break;
            case MatrixGlyph.Stop:
                g.FillRectangle(b, x + 2.5f, y + 2.5f, w - 5, h - 5);
                break;
            case MatrixGlyph.Export:
                g.DrawLine(p, x + w / 2f, y + 9, x + w / 2f, y + 2);
                g.DrawLines(p, new[] { new PointF(x + 3.5f, y + 5.5f), new PointF(x + w / 2f, y + 2), new PointF(x + w - 3.5f, y + 5.5f) });
                g.DrawLines(p, new[] { new PointF(x + 2, y + 8), new PointF(x + 2, y + h - 2), new PointF(x + w - 2, y + h - 2), new PointF(x + w - 2, y + 8) });
                break;
            case MatrixGlyph.Trash:
                g.DrawLine(p, x + 2, y + 3.5f, x + w - 2, y + 3.5f);
                g.DrawRectangle(p, x + 3.5f, y + 3.5f, w - 7, h - 5.5f);
                break;
            case MatrixGlyph.Filter:
                g.DrawPolygon(p, new[] { new PointF(x + 2, y + 2), new PointF(x + w - 2, y + 2), new PointF(x + 8.5f, y + 7.5f), new PointF(x + 8.5f, y + h - 2), new PointF(x + 5.5f, y + h - 3.5f), new PointF(x + 5.5f, y + 7.5f) });
                break;
            case MatrixGlyph.Refresh:
                g.DrawArc(p, x + 2, y + 2, w - 4, h - 4, 30, 290);
                break;
        }
    }
}

public class MatrixKpiTile : Control
{
    public string Caption { get; set; } = "Metrik";
    public string ValueText { get; set; } = "0";
    public Color AccentColor { get; set; } = MatrixTheme.Cyan;

    public MatrixKpiTile()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(265, 56);
    }

    public void UpdateMetric(string caption, string value)
    {
        Caption = caption;
        ValueText = value;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? MatrixTheme.RailBg);

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = MatrixTheme.CreateRoundedRect(rect, 9f);
        using SolidBrush bg = new(MatrixTheme.CardBg);
        using Pen border = new(MatrixTheme.CardBorder, 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        using GraphicsPath bar = MatrixTheme.CreateRoundedRect(new RectangleF(8f, 10f, 3.5f, Height - 20f), 2f);
        using SolidBrush accent = new(AccentColor);
        g.FillPath(accent, bar);

        using Font capFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font valFont = new("Consolas", 13.5F, FontStyle.Bold);

        TextRenderer.DrawText(g, Caption.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), capFont, new Rectangle(18, 7, Width - 26, 16), MatrixTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, ValueText, valFont, new Rectangle(18, 25, Width - 26, 24), MatrixTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

public class MatrixTextInput : Panel
{
    private readonly TextBox _inner = new();
    private bool _focused;

    public TextBox Inner => _inner;
    public string PlaceholderText
    {
        get => _inner.PlaceholderText;
        set => _inner.PlaceholderText = value;
    }

    [AllowNull]
    public override string Text
    {
        get => _inner.Text;
        set => _inner.Text = value ?? string.Empty;
    }

    public MatrixTextInput()
    {
        Size = new Size(260, 34);
        Padding = new Padding(10, 7, 10, 5);
        BackColor = MatrixTheme.RailBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _inner.BorderStyle = BorderStyle.None;
        _inner.Dock = DockStyle.Fill;
        _inner.BackColor = MatrixTheme.InputBg;
        _inner.ForeColor = MatrixTheme.TextBright;
        _inner.Font = new Font("Consolas", 9.5F);
        _inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _inner.TextChanged += (_, e) => OnTextChanged(e);
        Controls.Add(_inner);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? MatrixTheme.MatrixBg);

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = MatrixTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush bg = new(MatrixTheme.InputBg);
        using Pen pen = new(_focused ? MatrixTheme.Cyan : MatrixTheme.InputBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}
