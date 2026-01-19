using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedTextBox : UserControl
{
    private TextBox innerTextBox = new TextBox();

    public int BorderRadius { get; set; } = 15;
    public Color BorderColor { get; set; } = Color.Gray;
    public int BorderSize { get; set; } = 1;
    public Color BackgroundColor { get; set; } = Color.White;
    public Color ForegroundColor { get; set; } = Color.Black;

    public string PlaceholderText { get; set; } = "";

    public string TextValue
    {
        get => innerTextBox.Text;
        set => innerTextBox.Text = value;
    }

    public RoundedTextBox()
    {
        this.DoubleBuffered = true;
        this.Size = new Size(250, 40);

        innerTextBox.BorderStyle = BorderStyle.None;
        innerTextBox.BackColor = BackgroundColor;
        innerTextBox.ForeColor = ForegroundColor;
        innerTextBox.Font = new Font("Segoe UI", 10F);
        innerTextBox.Location = new Point(10, 10);
        innerTextBox.Width = this.Width - 20;
        innerTextBox.TextChanged += (s, e) => Invalidate();

        this.Controls.Add(innerTextBox);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        using (var path = GetRoundPath(rect, BorderRadius))
        using (var brush = new SolidBrush(BackgroundColor))
        using (var pen = new Pen(BorderColor, BorderSize))
        {
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
        }

        // Placeholder text
        if (string.IsNullOrWhiteSpace(innerTextBox.Text) && !string.IsNullOrEmpty(PlaceholderText))
        {
            TextRenderer.DrawText(
                e.Graphics, PlaceholderText, innerTextBox.Font,
                new Point(12, (this.Height - innerTextBox.Font.Height) / 2),
                Color.Gray);
        }
    }

    private GraphicsPath GetRoundPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        path.StartFigure();
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        innerTextBox.Width = this.Width - 20;
        innerTextBox.Location = new Point(10, (this.Height - innerTextBox.Height) / 2);
    }
}

