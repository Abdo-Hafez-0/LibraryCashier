using System.Drawing;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype.Controls
{
    /// <summary>
    /// Sidebar navigation item with an active-state accent bar.
    /// </summary>
    public sealed class NavButton : Button
    {
        private bool _active;

        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value;
                BackColor = value ? ProtoTheme.SidebarActive : ProtoTheme.SidebarBg;
                ForeColor = Color.White;
                Font = ProtoTheme.FontFor(10.5f, value ? FontStyle.Bold : FontStyle.Regular);
                Invalidate();
            }
        }

        public NavButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = ProtoTheme.SidebarItem;
            FlatAppearance.MouseDownBackColor = ProtoTheme.SidebarActive;
            TextAlign = ContentAlignment.MiddleLeft;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Height = 44; Width = 190;
            Margin = new Padding(0, 0, 0, 6);
            Padding = new Padding(14, 0, 0, 0);
            Font = ProtoTheme.FontFor(10.5f);
            ForeColor = Color.FromArgb(214, 223, 234);
            BackColor = ProtoTheme.SidebarBg;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_active)
            {
                using (var b = new SolidBrush(ProtoTheme.Highlight))
                    e.Graphics.FillRectangle(b, 0, 5, 4, Height - 10);
            }
        }
    }
}
