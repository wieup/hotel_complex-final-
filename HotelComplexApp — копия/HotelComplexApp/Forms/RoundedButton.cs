using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HotelComplexApp;

// Кнопка с полностью скруглёнными концами.
// Цвета берутся из обычных свойств Button, поэтому оформление AppTheme работает как раньше.
public class RoundedButton : Button
{
    private bool _hover;
    private bool _pressed;

    // Значок «питание» слева от текста (для кнопки «Выход»)
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowPowerIcon { get; set; }

    // Радиус скругления углов: -1 - «таблетка» (как раньше), 0 - прямые углы, 4 - слегка скруглённые
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = -1;

    public RoundedButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(ParentBackColor());
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color fill = BackColor;
        Color textColor = ForeColor;

        if (!Enabled)
        {
            fill = Color.FromArgb(225, 220, 215);
            textColor = Color.FromArgb(140, 135, 130);
        }
        else if (_pressed && FlatAppearance.MouseDownBackColor != Color.Empty)
        {
            fill = FlatAppearance.MouseDownBackColor;
        }
        else if (_hover && FlatAppearance.MouseOverBackColor != Color.Empty)
        {
            fill = FlatAppearance.MouseOverBackColor;
        }

        var rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        using (var path = CornerRadius < 0 ? Pill(rect) : RoundRect(rect, CornerRadius))
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);

            if (FlatAppearance.BorderSize > 0)
            {
                using var pen = new Pen(FlatAppearance.BorderColor, FlatAppearance.BorderSize);
                g.DrawPath(pen, path);
            }
        }

        if (ShowPowerIcon)
        {
            const int icon = 16, gap = 8;
            var textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
            int x = (Width - (icon + gap + textSize.Width)) / 2;

            DrawPowerIcon(g, new RectangleF(x, (Height - icon) / 2f, icon, icon), textColor);

            var textRect = new Rectangle(x + icon + gap, 0, textSize.Width + 6, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            return;
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    // Круг с разрывом сверху и вертикальная черта
    private static void DrawPowerIcon(Graphics g, RectangleF r, Color color)
    {
        using var pen = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawArc(pen, r.X + 1, r.Y + 2, r.Width - 2, r.Height - 2, 300f, 300f);
        g.DrawLine(pen, r.X + r.Width / 2f, r.Y, r.X + r.Width / 2f, r.Y + r.Height * 0.5f);
    }

    // Первый непрозрачный цвет фона среди родителей (у прозрачной панели Clear давал бы чёрный)
    private Color ParentBackColor()
    {
        for (Control? c = Parent; c != null; c = c.Parent)
            if (c.BackColor.A == 255) return c.BackColor;
        return SystemColors.Control;
    }

    private static GraphicsPath RoundRect(RectangleF r, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(r);
            return path;
        }

        float d = radius * 2f;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // Прямоугольник с полукруглыми левым и правым краями
    private static GraphicsPath Pill(RectangleF r)
    {
        float d = Math.Min(r.Height, r.Width);
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 90, 180);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
        path.CloseFigure();
        return path;
    }
}
