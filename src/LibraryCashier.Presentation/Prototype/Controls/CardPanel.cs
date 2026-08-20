using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype.Controls
{
    /// <summary>
    /// Rounded card panel used for prototype cards / sections.
    /// </summary>
    public sealed class CardPanel : Panel
    {
        public int CornerRadius { get; set; }
        public Color BorderColor { get; set; }

        public CardPanel()
        {
            CornerRadius = 12;
            BorderColor = ProtoTheme.Border;
            BackColor = ProtoTheme.CardBg;
            BorderStyle = BorderStyle.None;
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            using (var b = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(b, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            using (var p = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(p, path);
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            if (radius <= 0)
            {
                path.AddRectangle(r);
                path.CloseFigure();
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
