using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class BackupRestoreView : UserControl
    {
        private readonly DataGridView _grid = new DataGridView();

        public BackupRestoreView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Backup & Restore", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(300, 30); heading.Location = new Point(0, 0);
            var sub = ProtoTheme.Subtitle("Keeping your business data safe. This demo simulates automatic backups only.");
            sub.Size = new Size(760, 20); sub.Location = new Point(0, 30);

            // Info card
            var info = new CardPanel { Location = new Point(0, 62), Size = new Size(760, 96) };
            var bar = new Panel { Location = new Point(0, 0), Size = new Size(5, 96), BackColor = ProtoTheme.Accent };
            var t1 = ProtoTheme.Label("Automatic backups protect your store data", 13f, true, ProtoTheme.TextMain);
            t1.Size = new Size(700, 22); t1.Location = new Point(24, 16);
            var t2 = ProtoTheme.Label("A backup is created automatically every hour. Overnight back ups go to the backups folder.", 9.5f, false, ProtoTheme.TextSecondary);
            t2.Size = new Size(700, 18); t2.Location = new Point(24, 44);
            var t3 = ProtoTheme.Label("Next backup: in 32 minutes", 9.5f, false, ProtoTheme.Accent);
            t3.Size = new Size(300, 18); t3.Location = new Point(24, 66);
            info.Controls.Add(t3); info.Controls.Add(t2); info.Controls.Add(t1); info.Controls.Add(bar);

            var now = ProtoTheme.AccentButton("Backup Now", 130, 42); now.Location = new Point(0, 176);
            now.Click += (s, e) => DoBackupNow();
            var restore = ProtoTheme.SecondaryButton("Restore Backup", 150, 42); restore.Location = new Point(142, 176);
            restore.Click += (s, e) => new DemoDialog("Restore Backup", "The selected backup would be restored.\n\n(Demo only \u2014 no real data is touched.)").ShowDialog(ParentForm);
            var open = ProtoTheme.SecondaryButton("Open Backup Folder", 170, 42); open.Location = new Point(304, 176);
            open.Click += (s, e) => new DemoDialog("Open Backup Folder", "The backup folder would open in Explorer.\n\n(Demo only.)").ShowDialog(ParentForm);

            var tblL = ProtoTheme.SectionTitle("Recent Backups");
            tblL.Size = new Size(300, 28); tblL.Location = new Point(0, 236);

            ProtoTheme.StyleGrid(_grid);
            _grid.Location = new Point(0, 268); _grid.Size = new Size(900, 340);
            _grid.Columns.Add("date", "Backup Date");
            _grid.Columns.Add("size", "Size");
            _grid.Columns.Add("status", "Status");
            _grid.Columns["date"].FillWeight = 200;
            _grid.Columns["size"].FillWeight = 70;
            _grid.Columns["status"].FillWeight = 70;

            Controls.Add(_grid); Controls.Add(tblL);
            Controls.Add(open); Controls.Add(restore); Controls.Add(now);
            Controls.Add(info);
            Controls.Add(sub); Controls.Add(heading);

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            _grid.Rows.Clear();
            foreach (var b in DemoStore.Backups)
                _grid.Rows.Add(b.When.ToString("dd/MM/yyyy HH:mm"), b.Size, b.Status);
        }

        private void DoBackupNow()
        {
            var b = new DemoBackup { When = DateTime.Now, Size = "2.4 MB", Status = "Valid" };
            DemoStore.Backups.Insert(0, b);
            RefreshGrid();
            new DemoDialog("Backup Completed",
                "Backup created successfully.\n\nFile: library.backup_" + b.When.ToString("yyyyMMdd_HHmmss") +
                "\nStatus: Valid\n\n(Demo only \u2014 it is simulated, not written to disk.)").ShowDialog(ParentForm);
        }
    }
}
