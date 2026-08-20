using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class CashierView : UserControl
    {
        private class CartLine { public DemoProduct Product; public int Qty; }

        private readonly List<CartLine> _cart = new List<CartLine>();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly TextBox _txtBarcode = new TextBox();
        private readonly ListBox _lstResults = new ListBox();
        private readonly DataGridView _cartGrid = new DataGridView();
        private readonly Label _lblSubtotal = new Label();
        private readonly Label _lblDiscount = new Label();
        private readonly Label _lblTotal = new Label();
        private readonly Label _lblChange = new Label();
        private readonly TextBox _txtPaid = new TextBox();
        private readonly Label _lblCount = new Label();

        public CashierView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            // ---------- LEFT ZONE ----------
            var subL = ProtoTheme.Subtitle("Search or scan a product, or pick a frequent item to start a new sale.");
            subL.Size = new Size(700, 20); subL.Location = new Point(0, 0);

            var sLbl = ProtoTheme.Label("SEARCH PRODUCT", 8.5f, true, ProtoTheme.TextSecondary);
            sLbl.Size = new Size(300, 16); sLbl.Location = new Point(1, 26);
            _txtSearch.Font = ProtoTheme.FontFor(11f);
            _txtSearch.BorderStyle = BorderStyle.FixedSingle;
            _txtSearch.Location = new Point(0, 44); _txtSearch.Size = new Size(428, 30);
            _txtSearch.ForeColor = ProtoTheme.TextSecondary; _txtSearch.Text = "Search by name, code or barcode...";
            _txtSearch.GotFocus += (s, e) => { if (_txtSearch.Text == "Search by name, code or barcode...") { _txtSearch.Text = ""; _txtSearch.ForeColor = ProtoTheme.TextMain; } };
            _txtSearch.TextChanged += OnSearchChanged;
            _txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AddFromResults(); } };

            var addBtn = ProtoTheme.AccentButton("Add", 68, 30); addBtn.Location = new Point(436, 44);
            addBtn.Click += (s, e) => AddFromResults();

            var bLbl = ProtoTheme.Label("SCAN / CODE (ENTER)", 8.5f, true, ProtoTheme.TextSecondary);
            bLbl.Size = new Size(300, 16); bLbl.Location = new Point(1, 82);
            _txtBarcode.Font = ProtoTheme.FontFor(11f);
            _txtBarcode.BorderStyle = BorderStyle.FixedSingle;
            _txtBarcode.Location = new Point(0, 100); _txtBarcode.Size = new Size(300, 30);
            _txtBarcode.ForeColor = ProtoTheme.TextSecondary; _txtBarcode.Text = "Barcode / product code";
            _txtBarcode.GotFocus += (s, e) => { if (_txtBarcode.Text == "Barcode / product code") { _txtBarcode.Text = ""; _txtBarcode.ForeColor = ProtoTheme.TextMain; } };
            _txtBarcode.KeyDown += OnBarcodeEnter;

            _lstResults.Visible = false;
            _lstResults.Location = new Point(0, 134); _lstResults.Size = new Size(430, 120);
            _lstResults.Font = ProtoTheme.FontFor(10f);
            _lstResults.BorderStyle = BorderStyle.FixedSingle;
            _lstResults.DoubleClick += (s, e) => AddFromResults();

            var freqL = ProtoTheme.SectionTitle("Frequent Products");
            freqL.Size = new Size(700, 28); freqL.Location = new Point(0, 264);

            var flow = new FlowLayoutPanel { Location = new Point(0, 294), Size = new Size(700, 104), FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.Transparent };
            foreach (var p in DemoStore.Frequent)
            {
                var b = ProtoTheme.SecondaryButton(p.Name + "  \u2022  " + p.SellingPrice.ToString("N2"), 212, 46);
                b.Margin = new Padding(0, 0, 10, 10);
                b.Font = ProtoTheme.FontFor(9.5f, FontStyle.Bold);
                b.Tag = p;
                b.Click += (s, e) => AddToCart((DemoProduct)((Button)s).Tag);
                flow.Controls.Add(b);
            }

            var cartL = ProtoTheme.SectionTitle("Current Sale");
            cartL.Size = new Size(700, 28); cartL.Location = new Point(0, 410);
            _lblCount.Font = ProtoTheme.FontFor(9f);
            _lblCount.ForeColor = ProtoTheme.TextSecondary;
            _lblCount.TextAlign = ContentAlignment.MiddleLeft;
            _lblCount.Size = new Size(220, 20); _lblCount.Location = new Point(120, 414);

            ProtoTheme.StyleGrid(_cartGrid);
            _cartGrid.Location = new Point(0, 440); _cartGrid.Size = new Size(700, 200);
            _cartGrid.Columns.Add("product", "Product");
            _cartGrid.Columns.Add("qty", "Qty");
            _cartGrid.Columns.Add("price", "Unit Price");
            _cartGrid.Columns.Add("total", "Total");
            _cartGrid.Columns["product"].FillWeight = 190;
            _cartGrid.Columns["qty"].FillWeight = 45;
            _cartGrid.Columns["price"].FillWeight = 75;
            _cartGrid.Columns["total"].FillWeight = 85;

            var minus = ProtoTheme.SecondaryButton("\u2212 Qty", 128, 36); minus.Location = new Point(0, 652);
            minus.Click += (s, e) => DecQty();
            var plus = ProtoTheme.SecondaryButton("+ Qty", 128, 36); plus.Location = new Point(136, 652);
            plus.Click += (s, e) => IncQty();
            var remove = ProtoTheme.DangerButton("Remove Item", 148, 36); remove.Location = new Point(272, 652);
            remove.Click += (s, e) => RemoveItem();

            // ---------- RIGHT ZONE: PAYMENT ----------
            var pay = new CardPanel { Location = new Point(724, 0), Size = new Size(446, 520) };
            var pt = ProtoTheme.Label("PAYMENT", 10f, true, ProtoTheme.TextSecondary);
            pt.Size = new Size(410, 18); pt.Location = new Point(18, 14);

            var subC = ProtoTheme.Label("Subtotal", 10.5f, false, ProtoTheme.TextSecondary);
            subC.SetBounds(18, 58, 200, 24);
            _lblSubtotal.Font = ProtoTheme.FontFor(12f, FontStyle.Bold);
            _lblSubtotal.ForeColor = ProtoTheme.TextMain;
            _lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            _lblSubtotal.SetBounds(150, 58, 278, 26);

            var disC = ProtoTheme.Label("Discount", 10.5f, false, ProtoTheme.TextSecondary);
            disC.SetBounds(18, 88, 200, 24);
            _lblDiscount.Font = ProtoTheme.FontFor(12f);
            _lblDiscount.ForeColor = ProtoTheme.TextSecondary;
            _lblDiscount.TextAlign = ContentAlignment.MiddleRight;
            _lblDiscount.SetBounds(150, 88, 278, 26);

            var line1 = new Panel { Location = new Point(18, 122), Size = new Size(410, 1), BackColor = ProtoTheme.Border };

            var totC = ProtoTheme.Label("TOTAL", 13f, true, ProtoTheme.TextMain);
            totC.SetBounds(18, 134, 120, 44);
            _lblTotal.Font = ProtoTheme.FontFor(30f, FontStyle.Bold);
            _lblTotal.ForeColor = ProtoTheme.Primary;
            _lblTotal.TextAlign = ContentAlignment.MiddleRight;
            _lblTotal.SetBounds(140, 130, 288, 52);

            var line2 = new Panel { Location = new Point(18, 188), Size = new Size(410, 1), BackColor = ProtoTheme.Border };

            var paidC = ProtoTheme.Label("AMOUNT PAID", 8.5f, true, ProtoTheme.TextSecondary);
            paidC.SetBounds(18, 204, 200, 16);
            _txtPaid.Font = ProtoTheme.FontFor(14f, FontStyle.Bold);
            _txtPaid.BorderStyle = BorderStyle.FixedSingle;
            _txtPaid.Location = new Point(18, 224); _txtPaid.Size = new Size(200, 34);
            _txtPaid.TextChanged += (s, e) => UpdateChange();
            _txtPaid.Text = "";
            _txtPaid.Enter += (s, e) => { if (_txtPaid.Text == "0") _txtPaid.Text = ""; };

            var chC = ProtoTheme.Label("CHANGE", 8.5f, true, ProtoTheme.TextSecondary);
            chC.SetBounds(240, 204, 160, 16);
            _lblChange.Font = ProtoTheme.FontFor(24f, FontStyle.Bold);
            _lblChange.ForeColor = ProtoTheme.Success;
            _lblChange.TextAlign = ContentAlignment.MiddleRight;
            _lblChange.SetBounds(150, 224, 278, 34);
            _lblChange.Text = "0.00";

            var complete = ProtoTheme.AccentButton("COMPLETE SALE", 410, 58);
            complete.Font = ProtoTheme.FontFor(12f, FontStyle.Bold);
            complete.Location = new Point(18, 300);
            complete.Click += (s, e) => CompleteSale();

            var clear = ProtoTheme.SecondaryButton("Clear cart", 200, 34);
            clear.Font = ProtoTheme.FontFor(9f);
            clear.Location = new Point(18, 372);
            clear.Click += (s, e) => { _cart.Clear(); RefreshCart(); };

            var note = ProtoTheme.Label("Demo \u2022 nothing is saved to a database", 8.5f, false, ProtoTheme.TextSecondary);
            note.Size = new Size(410, 18); note.Location = new Point(18, 420); note.TextAlign = ContentAlignment.MiddleLeft;

            pay.Controls.Add(note); pay.Controls.Add(clear); pay.Controls.Add(complete);
            pay.Controls.Add(_lblChange); pay.Controls.Add(chC);
            pay.Controls.Add(_txtPaid); pay.Controls.Add(paidC);
            pay.Controls.Add(line2); pay.Controls.Add(_lblTotal); pay.Controls.Add(totC);
            pay.Controls.Add(line1); pay.Controls.Add(_lblDiscount); pay.Controls.Add(disC);
            pay.Controls.Add(_lblSubtotal); pay.Controls.Add(subC);
            pay.Controls.Add(pt);

            Controls.Add(pay);
            Controls.Add(remove); Controls.Add(plus); Controls.Add(minus);
            Controls.Add(_cartGrid); Controls.Add(_lblCount); Controls.Add(cartL);
            Controls.Add(flow); Controls.Add(freqL);
            Controls.Add(_lstResults); Controls.Add(_txtBarcode); Controls.Add(bLbl);
            Controls.Add(addBtn); Controls.Add(_txtSearch); Controls.Add(sLbl);
            Controls.Add(subL);

            RefreshCart();
        }

        // ---------- interactions ----------
        private void OnSearchChanged(object sender, EventArgs e)
        {
            string q = _txtSearch.Text.Trim();
            _lstResults.Items.Clear();
            if (q.Length == 0) { _lstResults.Visible = false; return; }
            int shown = 0;
            foreach (var p in DemoStore.Products)
            {
                if (p.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Code.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Barcode.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _lstResults.Items.Add(p.Name + "  (" + p.Code + ")  " + p.SellingPrice.ToString("N2"));
                    if (++shown >= 6) break;
                }
            }
            _lstResults.Visible = _lstResults.Items.Count > 0;
        }

        private void AddFromResults()
        {
            if (_lstResults.SelectedIndex < 0 && _lstResults.Items.Count > 0) _lstResults.SelectedIndex = 0;
            if (_lstResults.SelectedIndex < 0) return;
            string sel = _lstResults.Items[_lstResults.SelectedIndex].ToString();
            int cut = sel.IndexOf("  (");
            string name = cut > 0 ? sel.Substring(0, cut) : sel;
            var p = DemoStore.Products.Find(x => x.Name == name);
            if (p != null) AddToCart(p);
            _lstResults.Visible = false;
        }

        private void OnBarcodeEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            var p = DemoStore.FindByCode(_txtBarcode.Text);
            if (p == null)
                new DemoDialog("Not found", "No demo product matches that code / barcode.").ShowDialog(ParentForm);
            else
            {
                AddToCart(p); _txtBarcode.Clear(); _txtBarcode.Focus();
            }
        }

        private void AddToCart(DemoProduct p)
        {
            var line = _cart.Find(x => x.Product.Name == p.Name);
            if (line != null) line.Qty++;
            else _cart.Add(new CartLine { Product = p, Qty = 1 });
            RefreshCart();
        }

        private void IncQty() { int i = Selected(); if (i >= 0) { _cart[i].Qty++; RefreshCart(); } }
        private void DecQty() { int i = Selected(); if (i >= 0) { if (--_cart[i].Qty <= 0) _cart.RemoveAt(i); RefreshCart(); } }
        private void RemoveItem() { int i = Selected(); if (i >= 0) { _cart.RemoveAt(i); RefreshCart(); } }
        private int Selected() { return _cartGrid.CurrentRow == null ? -1 : _cartGrid.CurrentRow.Index; }

        private void RefreshCart()
        {
            _cartGrid.Rows.Clear();
            decimal sub = 0;
            foreach (var line in _cart)
            {
                decimal t = line.Qty * line.Product.SellingPrice;
                _cartGrid.Rows.Add(line.Product.Name, line.Qty.ToString(), line.Product.SellingPrice.ToString("N2"), t.ToString("N2"));
                sub += t;
            }
            _lblSubtotal.Text = sub.ToString("N2");
            _lblDiscount.Text = "0.00";
            _lblTotal.Text = sub.ToString("N2");
            _lblCount.Text = _cart.Count + " item" + (_cart.Count == 1 ? "" : "s") + " in cart";
            UpdateChange();
        }

        private void UpdateChange()
        {
            decimal paid;
            if (!decimal.TryParse(_txtPaid.Text, out paid)) paid = 0m;
            decimal total;
            if (!decimal.TryParse(_lblTotal.Text, out total)) total = 0m;
            decimal change = paid - total;
            _lblChange.ForeColor = change < 0 ? ProtoTheme.Danger : ProtoTheme.Success;
            _lblChange.Text = change.ToString("N2");
        }

        private void CompleteSale()
        {
            if (_cart.Count == 0)
            {
                new DemoDialog("Nothing to sell", "Add at least one item to the cart before completing the sale.").ShowDialog(ParentForm);
                return;
            }
            decimal total;
            if (!decimal.TryParse(_lblTotal.Text, out total)) total = 0m;
            decimal paid;
            if (!decimal.TryParse(_txtPaid.Text, out paid)) paid = 0m;
            if (paid < total && paid > 0)
            {
                new DemoDialog("Payment less than total", "Amount Paid cannot be less than the Total.").ShowDialog(ParentForm);
                return;
            }

            var sale = new DemoSale
            {
                Number = "DEMO-" + DemoStore.SaleCounter++,
                When = DateTime.Now,
                Payment = "Cash",
                Status = "Completed"
            };
            foreach (var l in _cart)
                sale.Items.Add(new DemoSaleItem { Product = l.Product.Name, Quantity = l.Qty, UnitPrice = l.Product.SellingPrice });
            DemoStore.Sales.Insert(0, sale);

            string num = sale.Number;
            decimal change = Math.Max(0, paid - total);
            _cart.Clear();
            RefreshCart();

            new DemoDialog("Sale Completed",
                "Sale " + num + " completed successfully.\n\nTotal: " + total.ToString("N2") +
                "\nAmount Paid: " + (paid == 0 ? total.ToString("N2") : paid.ToString("N2")) +
                "\nChange: " + change.ToString("N2") + "\n\n(Demo only \u2014 nothing was saved to a database.)").ShowDialog(ParentForm);
        }
    }
}
