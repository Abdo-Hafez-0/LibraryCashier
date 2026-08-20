using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class ProductsView : UserControl
    {
        private readonly TextBox _search = new TextBox();
        private readonly ComboBox _cat = new ComboBox();
        private readonly DataGridView _grid = new DataGridView();

        public ProductsView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Products", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(200, 30); heading.Location = new Point(0, 0);
            var countL = ProtoTheme.Label(DemoStore.Products.Count + " products", 10f, false, ProtoTheme.TextSecondary);
            countL.Size = new Size(160, 22); countL.Location = new Point(118, 8);

            // Toolbar row 1
            _search.Font = ProtoTheme.FontFor(10f);
            _search.BorderStyle = BorderStyle.FixedSingle;
            _search.Location = new Point(0, 44); _search.Size = new Size(300, 32);
            _search.ForeColor = ProtoTheme.TextSecondary;
            _search.Text = "Search products...";
            _search.GotFocus += (s, e) =>
            {
                if (_search.Text == "Search products...") { _search.Text = ""; _search.ForeColor = ProtoTheme.TextMain; }
            };
            _search.Leave += (s, e) =>
            {
                if (_search.Text.Length == 0) { _search.Text = "Search products..."; _search.ForeColor = ProtoTheme.TextSecondary; }
            };
            _search.TextChanged += (s, e) => Filter();

            _cat.Location = new Point(312, 44); _cat.Width = 180; _cat.Height = 32;
            _cat.DropDownStyle = ComboBoxStyle.DropDownList;
            _cat.Items.Add("All categories");
            foreach (var c in DemoStore.Categories) _cat.Items.Add(c);
            _cat.SelectedIndex = 0;
            _cat.SelectedIndexChanged += (s, e) => Filter();

            var add = ProtoTheme.AccentButton("+ Add Product", 150, 40); add.Location = new Point(1000, 40);
            add.Click += (s, e) => new DemoDialog("Add Product", "The real product form would open here.\n\n(Demo only \u2014 nothing is saved.)").ShowDialog(ParentForm);

            var edit = ProtoTheme.SecondaryButton("Edit", 90, 36); edit.Location = new Point(0, 90);
            edit.Click += (s, e) => new DemoDialog("Edit Product", "Editing the selected product.\n\n(Demo only \u2014 nothing is saved.)").ShowDialog(ParentForm);
            var deact = ProtoTheme.DangerButton("Deactivate", 120, 36); deact.Location = new Point(102, 90);
            deact.Click += (s, e) => new DemoDialog("Deactivate", "Marking the selected product as inactive.\n\n(Demo only \u2014 nothing is saved.)").ShowDialog(ParentForm);

            ProtoTheme.StyleGrid(_grid);
            _grid.Location = new Point(0, 146); _grid.Size = new Size(1150, 530);
            _grid.Columns.Add("name", "Product");
            _grid.Columns.Add("code", "Code");
            _grid.Columns.Add("barcode", "Barcode");
            _grid.Columns.Add("cat", "Category");
            _grid.Columns.Add("price", "Selling Price");
            _grid.Columns.Add("stock", "Stock");
            _grid.Columns.Add("status", "Status");
            _grid.Columns["name"].FillWeight = 170;
            _grid.Columns["cat"].FillWeight = 90;
            _grid.CellFormatting += StyleStatus;

            Controls.Add(_grid); Controls.Add(deact); Controls.Add(edit); Controls.Add(add);
            Controls.Add(_cat); Controls.Add(_search);
            Controls.Add(countL); Controls.Add(heading);

            Filter();
        }

        private void Filter()
        {
            string q = _search.Text.Trim();
            if (q == "Search products...") q = "";
            string cat = _cat.SelectedItem == null ? "All categories" : _cat.SelectedItem.ToString();
            _grid.Rows.Clear();
            foreach (var p in DemoStore.Products)
            {
                if (cat != "All categories" && p.Category != cat) continue;
                if (q.Length > 0 &&
                    p.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    p.Code.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    p.Barcode.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                string st = p.Stock == 0 ? "Out of Stock" : (p.Stock <= p.MinimumStock ? "Low Stock" : "Active");
                _grid.Rows.Add(p.Name, p.Code, p.Barcode, p.Category, p.SellingPrice.ToString("N2"), p.Stock.ToString(), st);
            }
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
