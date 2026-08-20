using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class ReturnsView : UserControl
    {
        private static int _returnCounter = 102;

        private readonly TextBox _search = new TextBox();
        private readonly Label _saleLabel = new Label();
        private readonly DataGridView _grid = new DataGridView();
        private readonly NumericUpDown _qty = new NumericUpDown();
        private readonly Label _lblSelected = new Label();
        private readonly Label _lblRefund = new Label();
        private DemoSale _current;

        public ReturnsView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
            if (DemoStore.Sales.Count > 0) LoadSale(DemoStore.Sales[0]);
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Returns", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(200, 30); heading.Location = new Point(0, 0);
            var sub = ProtoTheme.Subtitle("Find a demo sale, choose an item and quantity, then process the return.");
            sub.Size = new Size(720, 20); sub.Location = new Point(0, 30);

            _search.Font = ProtoTheme.FontFor(10f);
            _search.BorderStyle = BorderStyle.FixedSingle;
            _search.Location = new Point(0, 66); _search.Size = new Size(280, 32);
            var find = ProtoTheme.AccentButton("Find Sale", 120, 36); find.Location = new Point(290, 64);
            find.Click += (s, e) => FindSale();
            _search.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; FindSale(); } };

            _saleLabel.Font = ProtoTheme.FontFor(13f, FontStyle.Bold);
            _saleLabel.ForeColor = ProtoTheme.Primary;
            _saleLabel.Size = new Size(720, 26); _saleLabel.Location = new Point(0, 118);

            var itemsL = ProtoTheme.SectionTitle("Sale Items");
            itemsL.Size = new Size(700, 28); itemsL.Location = new Point(0, 156);

            ProtoTheme.StyleGrid(_grid);
            _grid.Location = new Point(0, 186); _grid.Size = new Size(700, 330);
            _grid.Columns.Add("product", "Product");
            _grid.Columns.Add("qty", "Quantity");
            _grid.Columns.Add("price", "Unit Price");
            _grid.Columns.Add("total", "Line Total");
            _grid.Columns["product"].FillWeight = 190;
            _grid.SelectionChanged += (s, e) => UpdateSummary();

            // Refund summary card
            var card = new CardPanel { Location = new Point(724, 40), Size = new Size(446, 330) };
            var ct = ProtoTheme.Label("REFUND SUMMARY", 10f, true, ProtoTheme.TextSecondary);
            ct.Size = new Size(410, 18); ct.Location = new Point(18, 14);
            var line = new Panel { Location = new Point(18, 42), Size = new Size(410, 1), BackColor = ProtoTheme.Border };

            var selC = ProtoTheme.Label("SELECTED ITEM", 8.5f, true, ProtoTheme.TextSecondary);
            selC.SetBounds(18, 58, 200, 16);
            _lblSelected.Font = ProtoTheme.FontFor(13f, FontStyle.Bold);
            _lblSelected.ForeColor = ProtoTheme.TextMain;
            _lblSelected.TextAlign = ContentAlignment.MiddleLeft;
            _lblSelected.SetBounds(18, 76, 410, 26);
            _lblSelected.Text = "\u2014";

            var qC = ProtoTheme.Label("RETURN QUANTITY", 8.5f, true, ProtoTheme.TextSecondary);
            qC.SetBounds(18, 116, 200, 16);
            _qty.MinimumSize = new Size(90, 30);
            _qty.Height = 34; _qty.Width = 120;
            _qty.Location = new Point(18, 136);
            _qty.Minimum = 1; _qty.Maximum = 100; _qty.Value = 1;
            _qty.ValueChanged += (s, e) => UpdateSummary();

            var rC = ProtoTheme.Label("REFUND AMOUNT", 8.5f, true, ProtoTheme.TextSecondary);
            rC.SetBounds(18, 190, 200, 16);
            _lblRefund.Font = ProtoTheme.FontFor(28f, FontStyle.Bold);
            _lblRefund.ForeColor = ProtoTheme.Success;
            _lblRefund.TextAlign = ContentAlignment.MiddleLeft;
            _lblRefund.SetBounds(18, 208, 410, 44);
            _lblRefund.Text = "0.00";

            card.Controls.Add(ct);
card.Controls.Add(line); card.Controls.Add(rC); card.Controls.Add(_lblRefund);
            card.Controls.Add(_qty); card.Controls.Add(qC);
            card.Controls.Add(_lblSelected); card.Controls.Add(selC);

            var refund = ProtoTheme.AccentButton("PROCESS RETURN / REFUND", 410, 58);
            refund.Font = ProtoTheme.FontFor(12f, FontStyle.Bold);
            refund.Location = new Point(724, 382);
            refund.Click += (s, e) => DoRefund();

            Controls.Add(refund); Controls.Add(card);
            Controls.Add(_grid); Controls.Add(itemsL);
            Controls.Add(_saleLabel); Controls.Add(find); Controls.Add(_search);
            Controls.Add(sub); Controls.Add(heading);
        }

        private void FindSale()
        {
            string q = _search.Text.Trim();
            DemoSale s = null;
            if (q.Length == 0 && DemoStore.Sales.Count > 0) s = DemoStore.Sales[0];
            else s = DemoStore.Sales.Find(x => x.Number.Equals(q, StringComparison.OrdinalIgnoreCase));
            if (s == null)
                new DemoDialog("Not found", "No demo sale matches that number.").ShowDialog(ParentForm);
            else LoadSale(s);
        }

        private void LoadSale(DemoSale s)
        {
            _current = s;
            _saleLabel.Text = "Sale " + s.Number + "  \u2022  " + s.When.ToString("dd/MM/yyyy HH:mm") + "  \u2022  Total " + s.Total.ToString("N2");
            _grid.Rows.Clear();
            foreach (var i in s.Items)
                _grid.Rows.Add(i.Product, i.Quantity.ToString(), i.UnitPrice.ToString("N2"), i.Total.ToString("N2"));
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            if (_current == null || _grid.CurrentRow == null)
            {
                _lblSelected.Text = "\u2014"; _lblRefund.Text = "0.00"; return;
            }
            string name = _grid.CurrentRow.Cells["product"].Value.ToString();
            var item = _current.Items.Find(x => x.Product == name);
            _lblSelected.Text = name;
            if (item != null)
            {
                int q = (int)_qty.Value; if (q > item.Quantity) q = item.Quantity;
                _lblRefund.Text = (q * item.UnitPrice).ToString("N2");
            }
            else _lblRefund.Text = "0.00";
        }

        private void DoRefund()
        {
            if (_current == null || _grid.CurrentRow == null)
            {
                new DemoDialog("Select an item", "Select a product row first.").ShowDialog(ParentForm);
                return;
            }
            string name = _grid.CurrentRow.Cells["product"].Value.ToString();
            var item = _current.Items.Find(x => x.Product == name);
            if (item == null) return;
            int q = (int)_qty.Value;
            if (q > item.Quantity) q = item.Quantity;
            decimal refund = q * item.UnitPrice;
            string num = "DEMO-RET-" + (_returnCounter++);
            new DemoDialog("Return Completed",
                "Return completed successfully.\n\nRefund: " + refund.ToString("N2") +
                "\nReturn #: " + num + "\n\n(Demo only \u2014 no real data changed.)").ShowDialog(ParentForm);
        }
    }
}
