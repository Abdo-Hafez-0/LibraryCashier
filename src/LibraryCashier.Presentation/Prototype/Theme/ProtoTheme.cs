using System.Drawing;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype
{
    /// <summary>
    /// Design tokens + UI builder helpers. Prototype-only; not production architecture.
    /// </summary>
    public static class ProtoTheme
    {
        // Palette
        public static readonly Color Primary = Color.FromArgb(30, 78, 121);
        public static readonly Color PrimaryDark = Color.FromArgb(21, 58, 92);
        public static readonly Color SidebarBg = Color.FromArgb(23, 32, 44);
        public static readonly Color SidebarItem = Color.FromArgb(45, 56, 71);
        public static readonly Color SidebarActive = Color.FromArgb(52, 120, 178);
        public static readonly Color Highlight = Color.FromArgb(64, 148, 214);
        public static readonly Color ContentBg = Color.FromArgb(238, 242, 247);
        public static readonly Color CardBg = Color.White;
        public static readonly Color Border = Color.FromArgb(222, 228, 235);
        public static readonly Color TextMain = Color.FromArgb(30, 41, 59);
        public static readonly Color TextSecondary = Color.FromArgb(110, 124, 143);
        public static readonly Color Success = Color.FromArgb(34, 165, 95);
        public static readonly Color Warning = Color.FromArgb(214, 150, 40);
        public static readonly Color Danger = Color.FromArgb(203, 62, 56);
        public static readonly Color Accent = Color.FromArgb(52, 120, 178);
        public static readonly Color AccentAlt = Color.FromArgb(124, 92, 190);

        public static Font FontFor(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);
        }

        public static Label Label(string text, float size = 10f, bool bold = false,
            Color? color = null, ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = text,
                Font = FontFor(size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? TextMain,
                AutoSize = false,
                TextAlign = align,
                BackColor = Color.Transparent
            };
        }

        public static Label SectionTitle(string text)
        {
            var l = Label(text, 14f, true, TextMain);
            l.Height = 28;
            l.Padding = new Padding(0, 4, 0, 0);
            return l;
        }

        public static Label Subtitle(string text)
        {
            var l = Label(text, 9.5f, false, TextSecondary);
            l.Height = 20;
            return l;
        }

        public static Color StatusColor(string status)
        {
            if (status == null) return TextSecondary;
            string s = status.ToLowerInvariant();
            if (s == "out of stock" || s == "cancelled" || s == "failed") return Danger;
            if (s == "low stock" || s == "pending") return Warning;
            if (s == "in stock" || s == "active" || s == "completed" || s == "valid") return Success;
            return TextSecondary;
        }

        public static Button AccentButton(string text, int width = 150, int height = 42)
        {
            var b = new Button
            {
                Text = text, Width = width, Height = height, Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat, Font = FontFor(10f, FontStyle.Bold),
                BackColor = Accent, ForeColor = Color.White
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 108, 160);
            b.FlatAppearance.MouseDownBackColor = Primary;
            return b;
        }

        public static Button SecondaryButton(string text, int width = 140, int height = 38)
        {
            var b = new Button
            {
                Text = text, Width = width, Height = height, Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat, Font = FontFor(9.5f),
                BackColor = CardBg, ForeColor = TextMain
            };
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = ContentBg;
            return b;
        }

        public static Button DangerButton(string text, int width = 140, int height = 38)
        {
            var b = new Button
            {
                Text = text, Width = width, Height = height, Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat, Font = FontFor(9.5f, FontStyle.Bold),
                BackColor = Danger, ForeColor = Color.White
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 52, 47);
            return b;
        }

        public static TextBox TextBoxField(string text, int width, int height = 32)
        {
            return new TextBox
            {
                Text = text, Width = width, Height = height,
                Font = FontFor(10f),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = CardBg;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 250);
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary;
            g.ColumnHeadersDefaultCellStyle.Font = FontFor(9f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.ColumnHeadersHeight = 38;
            g.DefaultCellStyle.Font = FontFor(9.5f);
            g.DefaultCellStyle.ForeColor = TextMain;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 235, 247);
            g.DefaultCellStyle.SelectionForeColor = TextMain;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.RowTemplate.Height = 36;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253);
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
