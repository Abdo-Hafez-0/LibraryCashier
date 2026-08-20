using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class DashboardView : UserControl
    {
        public DashboardView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var header = ProtoTheme.Label("Good morning. Here's today's overview.", 13f, false, ProtoTheme.TextSecondary);
            header.Size = new Size(700, 24); header.Location = new Point(0, 0);

            // KPI row
            var sc1 = new StatCard("Today's Sales", "12,450.00", ProtoTheme.Success, "+8% vs yesterday");
            var sc2 = new StatCard("Transactions", "38", ProtoTheme.Accent, "+4% this week");
            var sc3 = new StatCard("Items Sold", "127", ProtoTheme.AccentAlt, "across 9 categories");
            var sc4 = new StatCard("Low Stock", "7", ProtoTheme.Warning, "1 out of stock");
            sc1.Location = new Point(0, 28);
            sc2.Location = new Point(272, 28);
            sc3.Location = new Point(544, 28);
            sc4.Location = new Point(816, 28);

            var recent = BuildRecentTransactions(); recent.Location = new Point(0, 170);
            var low = BuildLowStockCard(); low.Location = new Point(690, 170);
            var freq = BuildFrequentCard(); freq.Location = new Point(0, 470);
            var chart = BuildChartCard(); chart.Location = new Point(690, 470);

            Controls.Add(header);
            Controls.Add(sc1); Controls.Add(sc2); Controls.Add(sc3); Controls.Add(sc4);
            Controls.Add(recent); Controls.Add(low); Controls.Add(freq); Controls.Add(chart);
        }

        private static CardPanel CardTitle(string title, int w, int h)
        {
            var card = new CardPanel { Size = new Size(w, h) };
            var t = ProtoTheme.SectionTitle(title);
            t.Size = new Size(w - 32, 24); t.Location = new Point(16, 14);
            card.Controls.Add(t);
            return card;
        }

        private CardPanel BuildRecentTransactions()
        {
            var card = CardTitle("Recent Transactions", 670, 286);
            var grid = new DataGridView();
            ProtoTheme.StyleGrid(grid);
            grid.Size = new Size(646, 224); grid.Location = new Point(12, 44);
            grid.Columns.Add("num", "Sale #");
            grid.Columns.Add("date", "Date");
            grid.Columns.Add("items", "Items");
            grid.Columns.Add("total", "Total");
            grid.Columns.Add("status", "Status");
            grid.Columns["num"].FillWeight = 70;
            grid.Columns["date"].FillWeight = 110;
            grid.Columns["items"].FillWeight = 60;
            grid.Columns["total"].FillWeight = 70;
            grid.CellFormatting += StyleStatus;
            int added = 0;
            foreach (var s in DemoStore.Sales)
            {
                if (added >= 6) break;
                int it = 0; foreach (var i in s.Items) it += i.Quantity;
                grid.Rows.Add(s.Number, s.When.ToString("dd/MM/yyyy HH:mm"), it + " items", s.Total.ToString("N2"), s.Status);
                added++;
            }
            card.Controls.Add(grid);
            return card;
        }

        private CardPanel BuildLowStockCard()
        {
            var card = CardTitle("Low Stock / Needs Attention", 470, 286);
            var grid = new DataGridView();
            ProtoTheme.StyleGrid(grid);
            grid.Size = new Size(446, 224); grid.Location = new Point(12, 44);
            grid.Columns.Add("product", "Product");
            grid.Columns.Add("stock", "Stock");
            grid.Columns.Add("status", "Status");
            grid.Columns["product"].FillWeight = 190;
            grid.Columns["status"].FillWeight = 80;
            grid.CellFormatting += StyleStatus;
            foreach (var p in DemoStore.Products)
            {
                if (p.Stock > p.MinimumStock) continue;
                string st = p.Stock == 0 ? "Out of Stock" : "Low Stock";
                grid.Rows.Add(p.Name, p.Stock.ToString(), st);
            }
            card.Controls.Add(grid);
            return card;
        }

        private CardPanel BuildFrequentCard()
        {
            var card = CardTitle("Popular / Frequent Products", 670, 200);
            var flow = new FlowLayoutPanel
            {
                Location = new Point(12, 52),
                Size = new Size(646, 132),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };
            foreach (var p in DemoStore.Frequent)
            {
                var b = ProtoTheme.SecondaryButton(p.Name + "  " + p.SellingPrice.ToString("N2"), 200, 58);
                b.Margin = new Padding(0, 0, 10, 10);
                b.Font = ProtoTheme.FontFor(9.5f, FontStyle.Bold);
                flow.Controls.Add(b);
            }
            card.Controls.Add(flow);
            return card;
        }

        private CardPanel BuildChartCard()
        {
            var card = CardTitle("Sales This Week", 470, 200);
            var chart = new BarChart { Size = new Size(446, 128), Location = new Point(16, 50) };
            chart.SetData(new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" },
                new[] { 8200m, 9800m, 7400m, 11200m, 9600m, 12450m, 8900m });
            card.Controls.Add(chart);
            return card;
        }

        private static void StyleStatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            var g = (DataGridView)sender;
            if (g.Columns[e.ColumnIndex].Name == "status")
                e.CellStyle.ForeColor = ProtoTheme.StatusColor(e.Value.ToString());
        }
    }
}
