using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.Views;

namespace LibraryCashier.Presentation.Forms
{
    /// <summary>
    /// Application shell for the client-facing prototype.
    /// Persistent sidebar navigation + a content host area that switches views.
    /// Prototype-only; will be redesigned for the production app.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly string[] _keys =
        {
            "dashboard", "cashier", "products", "inventory", "sales",
            "returns", "reports", "backup", "settings"
        };
        private static readonly string[] _titles =
        {
            "Dashboard", "Cashier / POS", "Products", "Inventory", "Sales History",
            "Returns", "Reports", "Backup & Restore", "Settings"
        };

        private readonly Panel _sidebar = new Panel();
        private readonly Panel _contentHost = new Panel();
        private readonly Label _sectionTitle = new Label();
        private readonly FlowLayoutPanel _nav = new FlowLayoutPanel();
        private readonly Dictionary<string, UserControl> _views = new Dictionary<string, UserControl>();
        private readonly Dictionary<string, NavButton> _navButtons = new Dictionary<string, NavButton>();

        public MainForm()
        {
            InitializeComponent();
            BuildShell();
        }

        private void BuildShell()
        {
            BackColor = ProtoTheme.ContentBg;
            Font = ProtoTheme.FontFor(10f);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1440, 860);
            MinimumSize = new Size(1280, 700);
            Text = "Library Cashier \u2014 Client Prototype";

            // Sidebar
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 216;
            _sidebar.BackColor = ProtoTheme.SidebarBg;

            // Sidebar header
            var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = ProtoTheme.SidebarBg };
            var title = ProtoTheme.Label("Library Cashier", 14f, true, Color.White);
            title.Size = new Size(184, 26); title.Location = new Point(18, 20);
            var sub = ProtoTheme.Label("Client Prototype", 9f, false, Color.FromArgb(150, 165, 182));
            sub.Size = new Size(184, 18); sub.Location = new Point(18, 48);
            var acc = new Panel { Size = new Size(42, 3), Location = new Point(18, 70), BackColor = ProtoTheme.Accent };
            header.Controls.Add(acc); header.Controls.Add(sub); header.Controls.Add(title);

            // Sidebar footer
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = ProtoTheme.SidebarBg };
            var v = ProtoTheme.Label("v0.2 \u2022 Client polish", 8.5f, false, Color.FromArgb(130, 145, 162));
            v.Size = new Size(184, 18); v.Location = new Point(18, 12);
            footer.Controls.Add(v);

            // Nav buttons
            _nav.Dock = DockStyle.Fill;
            _nav.FlowDirection = FlowDirection.TopDown;
            _nav.WrapContents = false;
            _nav.AutoScroll = true;
            _nav.BackColor = ProtoTheme.SidebarBg;
            _nav.Padding = new Padding(12, 6, 12, 6);

            _sidebar.Controls.Add(_nav);
            _sidebar.Controls.Add(footer);
            _sidebar.Controls.Add(header);

            // Content host
            _contentHost.Dock = DockStyle.Fill;
            _contentHost.BackColor = ProtoTheme.ContentBg;
            _contentHost.Padding = new Padding(26);

            // Top bar
            var topBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = ProtoTheme.Border };
            _sectionTitle.Dock = DockStyle.Left;
            _sectionTitle.Width = 420;
            _sectionTitle.Font = ProtoTheme.FontFor(14f, FontStyle.Bold);
            _sectionTitle.ForeColor = ProtoTheme.TextMain;
            _sectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            _sectionTitle.Padding = new Padding(26, 0, 0, 0);
            var badge = new Label
            {
                Text = "CLIENT PROTOTYPE",
                Dock = DockStyle.Right,
                Width = 200,
                TextAlign = ContentAlignment.MiddleRight,
                Font = ProtoTheme.FontFor(9f, FontStyle.Bold),
                ForeColor = ProtoTheme.Accent,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 26, 0)
            };
            topBar.Controls.Add(line);
            topBar.Controls.Add(_sectionTitle);
            topBar.Controls.Add(badge);

            Controls.Add(_contentHost);
            Controls.Add(topBar);
            Controls.Add(_sidebar);

            AddNav(0, "dashboard", "Dashboard");
            AddNav(1, "cashier", "Cashier");
            AddNav(2, "products", "Products");
            AddNav(3, "inventory", "Inventory");
            AddNav(4, "sales", "Sales History");
            AddNav(5, "returns", "Returns");
            AddNav(6, "reports", "Reports");
            AddNav(7, "backup", "Backup & Restore");
            AddNav(8, "settings", "Settings");

            ShowView("dashboard");
        }

        private void AddNav(int idx, string key, string text)
        {
            var b = new NavButton { Text = text };
            b.Click += (s, e) => ShowView(key);
            _navButtons[key] = b;
            _nav.Controls.Add(b);
        }

        private void ShowView(string key)
        {
            if (!_views.ContainsKey(key))
                _views[key] = CreateView(key);

            _contentHost.Controls.Clear();
            var v = _views[key];
            v.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(v);
            v.BringToFront();

            _sectionTitle.Text = TitleFor(key);
            foreach (var k in _keys)
            {
                NavButton b;
                if (_navButtons.TryGetValue(k, out b))
                    b.Active = (k == key);
            }
        }

        private static string TitleFor(string key)
        {
            for (int i = 0; i < _keys.Length; i++) if (_keys[i] == key) return _titles[i];
            return key;
        }

        private static UserControl CreateView(string key)
        {
            switch (key)
            {
                case "dashboard": return new DashboardView();
                case "cashier": return new CashierView();
                case "products": return new ProductsView();
                case "inventory": return new InventoryView();
                case "sales": return new SalesHistoryView();
                case "returns": return new ReturnsView();
                case "reports": return new ReportsView();
                case "backup": return new BackupRestoreView();
                case "settings": return new SettingsView();
                default: return new DashboardView();
            }
        }
    }
}
