using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class ReportsView : UserControl
    {
        public ReportsView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Reports", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(200, 30); heading.Location = new Point(0, 0);
            var sub = ProtoTheme.Subtitle("A visual summary of sales and stock (demo figures).");
            sub.Size = new Size(700, 20); sub.Location = new Point(0, 30);

            // Top: 4 KPI cards
            var sc1 = new StatCard("Sales Today", "12,450.00", ProtoTheme.Success);
            var sc2 = new StatCard("This Week", "67,950.00", ProtoTheme.Accent);
            var sc3 = new StatCard("Top Product", "A4 Notebook 80pg", ProtoTheme.AccentAlt);
            var sc4 = new StatCard("Returns", "1,740.00", ProtoTheme.Warning);
            sc1.Location = new Point(0, 64); sc2.Location = new Point(272, 64);
            sc3.Location = new Point(544, 64); sc4.Location = new Point(816, 64);

            // Bottom: chart card + top products card (side by side, no overlap)
            var chart = new CardPanel { Location = new Point(0, 210), Size = new Size(565, 330) };
            var t1 = ProtoTheme.SectionTitle("Revenue by Category");
            t1.Size = new Size(533, 24); t1.Location = new Point(16, 14);
            var bc = new BarChart { Size = new Size(533, 268), Location = new Point(16, 46) };
            bc.SetData(new[] { "Pens", "Notebooks", "Books", "Folders", "Supplies" },
                new[] { 2450m, 5200m, 3100m, 950m, 6800m });
            chart.Controls.Add(bc); chart.Controls.Add(t1);

            var top = new CardPanel { Location = new Point(585, 210), Size = new Size(585, 330) };
            var t2 = ProtoTheme.SectionTitle("Top Products This Week");
            t2.Size = new Size(553, 24); t2.Location = new Point(16, 14);
            var grid = new DataGridView();
            ProtoTheme.StyleGrid(grid);
            grid.Size = new Size(553, 268); grid.Location = new Point(16, 44);
            grid.Columns.Add("name", "Product");
            grid.Columns.Add("qty", "Sold");
            grid.Columns.Add("total", "Revenue");
            grid.Columns["name"].FillWeight = 200;
            grid.Columns["qty"].FillWeight = 60;
            grid.Columns["total"].FillWeight = 80;
            grid.Rows.Add("A4 Notebook 80pg", "61", "3,965.00");
            grid.Rows.Add("Blue Ballpoint Pen", "84", "1,260.00");
            grid.Rows.Add("2B Pencil", "112", "952.00");
            grid.Rows.Add("Colored Markers Set", "41", "1,968.00");
            top.Controls.Add(grid); top.Controls.Add(t2);

            Controls.Add(top); Controls.Add(chart);
            Controls.Add(sc4); Controls.Add(sc3); Controls.Add(sc2); Controls.Add(sc1);
            Controls.Add(sub); Controls.Add(heading);
        }
    }
}
