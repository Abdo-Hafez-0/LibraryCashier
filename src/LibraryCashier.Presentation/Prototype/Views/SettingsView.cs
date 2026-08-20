using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class SettingsView : UserControl
    {
        public SettingsView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Settings", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(200, 30); heading.Location = new Point(0, 0);
            var sub = ProtoTheme.Subtitle("Store and application configuration. Demo values only \u2014 nothing is persisted.");
            sub.Size = new Size(860, 20); sub.Location = new Point(0, 30);

            var store = SettingsCard("Store Information"); store.Location = new Point(0, 64);
            AddSetting(store, 56, "Store name", "Al Mustafa Library & Stationery");
            AddSetting(store, 112, "Phone", "031-2345678");
            AddSetting(store, 168, "Address", "Main Street, City Center");

            var receipt = SettingsCard("Receipt Settings"); receipt.Location = new Point(590, 64);
            AddSetting(receipt, 56, "Receipt header", "Thank you for shopping!");
            AddSetting(receipt, 112, "Footer message", "Goods sold are not returnable");
            AddSetting(receipt, 168, "Paper width (mm)", "80");

            var backup = SettingsCard("Backup Settings"); backup.Location = new Point(0, 400);
            AddSetting(backup, 56, "Auto backup interval", "Every 1 hour");
            AddSetting(backup, 112, "Keep last", "10 backups");
            AddSetting(backup, 168, "Backup folder", "C:\\LibraryCashier\\backups");

            var low = SettingsCard("Low Stock Settings"); low.Location = new Point(590, 400);
            AddSetting(low, 56, "Low stock threshold", "Below minimum");
            AddSetting(low, 112, "Warn on cashier", "Yes");
            AddSetting(low, 168, "Notify at login", "Yes");

            Controls.Add(low); Controls.Add(backup); Controls.Add(receipt); Controls.Add(store);
            Controls.Add(sub); Controls.Add(heading);
        }

        private static Control SettingsCard(string title)
        {
            var card = new CardPanel { Size = new Size(560, 320) };
            var t = ProtoTheme.SectionTitle(title);
            t.Size = new Size(532, 24); t.Location = new Point(16, 14);
            card.Controls.Add(t);
            var save = ProtoTheme.AccentButton("Save Settings", 140, 40);
            save.Location = new Point(16, 260);
            save.Click += (s, e) => new DemoDialog("Settings Saved", "Your changes were saved (demo).\n\nNothing is persisted in this prototype.").ShowDialog(((Control)s).FindForm());
            card.Controls.Add(save);
            return card;
        }

        private static void AddSetting(Control card, int y, string caption, string value)
        {
            var c = ProtoTheme.Label(caption, 9.5f, false, ProtoTheme.TextSecondary);
            c.SetBounds(16, y, 190, 20);
            var tb = ProtoTheme.TextBoxField(value, 330);
            tb.Location = new Point(210, y - 3);
            card.Controls.Add(tb);
            card.Controls.Add(c);
        }
    }
}
