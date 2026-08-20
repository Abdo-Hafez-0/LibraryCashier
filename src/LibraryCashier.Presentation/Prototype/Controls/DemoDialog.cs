using System.Drawing;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype.Controls
{
    /// <summary>
    /// Small consistent modal dialog used across the prototype (demo only).
    /// </summary>
    public sealed class DemoDialog : Form
    {
        private bool _drag;
        private Point _start;

        public DemoDialog(string title, string message, bool showOk = true)
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = ProtoTheme.CardBg;
            ClientSize = new Size(440, 230);
            ShowInTaskbar = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = ProtoTheme.Primary };
            var t = ProtoTheme.Label(title, 13f, true, Color.White);
            t.Dock = DockStyle.Left; t.Width = 360; t.Padding = new Padding(22, 0, 0, 0); t.TextAlign = ContentAlignment.MiddleLeft;
            var close = new Label
            {
                Text = "\u2715", Dock = DockStyle.Right, Width = 50, TextAlign = ContentAlignment.MiddleCenter,
                Font = ProtoTheme.FontFor(14f, FontStyle.Bold), ForeColor = Color.White, Cursor = Cursors.Hand
            };
            close.Click += (s, e) => Close();
            header.Controls.Add(close); header.Controls.Add(t);
            header.MouseDown += (s, e) => { _drag = true; _start = new Point(e.X, e.Y); };
            header.MouseMove += (s, e) => { if (_drag) { var p = PointToScreen(e.Location); Location = new Point(p.X - _start.X, p.Y - _start.Y); } };
            header.MouseUp += (s, e) => _drag = false;

            var msg = new Label
            {
                Text = message, Font = ProtoTheme.FontFor(10.5f), ForeColor = ProtoTheme.TextMain,
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false
            };
            msg.Dock = DockStyle.Fill; msg.Padding = new Padding(24, 14, 24, 0);

            var foot = new Panel { Dock = DockStyle.Bottom, Height = 62 };
            if (showOk)
            {
                var ok = ProtoTheme.AccentButton("OK", 100, 38);
                ok.Dock = DockStyle.Right; ok.Margin = new Padding(0, 12, 18, 0);
                ok.Click += (s, e) => Close();
                foot.Controls.Add(ok);
            }

            Controls.Add(msg);
            Controls.Add(foot);
            Controls.Add(header);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var p = new Pen(ProtoTheme.Border))
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }
    }
}
