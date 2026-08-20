using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class InventoryView : UserControl
    {
        private readonly DataGridView _grid = new DataGridView();

        public InventoryView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            int total = DemoStore.Products.Count, low = 0, outOf = 0, items = 0;
            foreach (var p in DemoStore.Products)
            {
                items += p.Stock;
                if (p.Stock == 0) outOf++;
                else if (p.Stock <= p.MinimumStock) low++;
            }

            var sc1 = new StatCard("Total Products", total.ToString(), ProtoTheme.Accent);
            var sc2 = new StatCard("Low Stock", low.ToString(), ProtoTheme.Warning);
            var sc3 = new StatCard("Out of Stock", outOf.ToString(), ProtoTheme.Danger, "needs restock now");
            var sc4 = new StatCard("Total Items", items.ToString(), ProtoTheme.AccentAlt);
            sc1.Location = new Point(0, 0); sc2.Location = new Point(272, 0);
            sc3.Location = new Point(544, 0); sc4.Location = new Point(816, 0);

            var sub = ProtoTheme.Subtitle("Live stock status across all demo products.");
            sub.Size = new Size(600, 20); sub.Location = new Point(0, 132);

            var add = ProtoTheme.AccentButton("Add Stock", 130, 42); add.Location = new Point(0, 160);
            add.Click += (s, e) => new DemoDialog("Add Stock", "The stock-in form would open here.\n\n(Demo only.)").ShowDialog(ParentForm);
            var adj = ProtoTheme.SecondaryButton("Adjust Stock", 130, 42); adj.Location = new Point(142, 160);
            adj.Click += (s, e) => new DemoDialog("Adjust Stock", "The adjustment form would open here.\n\n(Demo only.)").ShowDialog(ParentForm);
            var hist = ProtoTheme.SecondaryButton("View History", 130, 42); hist.Location = new Point(284, 160);
            hist.Click += (s, e) => new DemoDialog("View History", "Stock movement history would open here.\n\n(Demo only.)").ShowDialog(ParentForm);

            ProtoTheme.StyleGrid(_grid);
            _grid.Location = new Point(0, 224); _grid.Size = new Size(1150, 460);
            _grid.Columns.Add("product", "Product");
            _grid.Columns.Add("stock", "Stock");
            _grid.Columns.Add("min", "Minimum");
            _grid.Columns.Add("status", "Status");
            _grid.Columns["product"].FillWeight = 200;
            _grid.Columns["stock"].FillWeight = 60;
            _grid.Columns["min"].FillWeight = 60;
            _grid.Columns["status"].FillWeight = 90;
            _grid.CellFormatting += StyleStatus;
            _grid.CellFormatting += EmphasizeOutOfStock;
            foreach (var p in DemoStore.Products)
            {
                string st = p.Stock == 0 ? "Out of Stock" : (p.Stock <= p.MinimumStock ? "Low Stock" : "In Stock");
                _grid.Rows.Add(p.Name, p.Stock.ToString(), p.MinimumStock.ToString(), st);
            }

            Controls.Add(_grid); Controls.Add(hist); Controls.Add(adj); Controls.Add(add); Controls.Add(sub);
            Controls.Add(sc4); Controls.Add(sc3); Controls.Add(sc2); Controls.Add(sc1);
        }

        private static void StyleStatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            var g = (DataGridView)sender;
            if (g.Columns[e.ColumnIndex].Name == "status")
            {
                e.CellStyle.ForeColor = ProtoTheme.StatusColor(e.Value.ToString());
                e.CellStyle.Font = ProtoTheme.FontFor(9.5f, FontStyle.Bold);
            }
        }

        private static void EmphasizeOutOfStock(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var g = (DataGridView)sender;
            if (g.Rows[e.RowIndex].Cells["status"].Value == null) return;
            if (g.Rows[e.RowIndex].Cells["status"].Value.ToString() == "Out of Stock" &&
                g.Columns[e.ColumnIndex].Name == "stock")
            {
                e.CellStyle.ForeColor = ProtoTheme.Danger;
                e.CellStyle.Font = ProtoTheme.FontFor(9.5f, FontStyle.Bold);
            }
        }
    }
}
