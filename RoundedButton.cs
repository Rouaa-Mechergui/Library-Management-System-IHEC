using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedButton : Button
{
    public int BorderRadius { get; set; } = 20;
    public Color BackgroundColor { get; set; } = Color.White;
    public Color BorderColor { get; set; } = Color.Black;
    public int BorderSize { get; set; } = 2;

    public RoundedButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = BackgroundColor;
        ForeColor = Color.Black;
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rectSurface = ClientRectangle;
        Rectangle rectBorder = Rectangle.Inflate(rectSurface, -BorderSize, -BorderSize);

        using (GraphicsPath path = GetFigurePath(rectSurface, BorderRadius))
        using (SolidBrush brush = new SolidBrush(BackgroundColor))
        using (Pen pen = new Pen(BorderColor, BorderSize))
        {
            // Appliquer la forme arrondie
            Region = new Region(path);

            // Dessiner le fond
            g.FillPath(brush, path);

            // Dessiner la bordure si nécessaire
            if (BorderSize > 0)
                g.DrawPath(pen, path);
        }

        // Dessiner le texte (toujours après le fond)
        TextRenderer.DrawText(
            g, Text, Font, rectSurface, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        );
    }

    private GraphicsPath GetFigurePath(Rectangle rect, int radius)
    {
        float r = radius;
        GraphicsPath path = new GraphicsPath();
        path.StartFigure();
        path.AddArc(rect.X, rect.Y, r, r, 180, 90);
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
        path.CloseFigure();
        return path;
    }
}


