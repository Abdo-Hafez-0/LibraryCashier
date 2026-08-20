using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCashier.Presentation.Prototype;
using LibraryCashier.Presentation.Prototype.Controls;
using LibraryCashier.Presentation.Prototype.DemoData;

namespace LibraryCashier.Presentation.Prototype.Views
{
    public sealed class SalesHistoryView : UserControl
    {
        private readonly TextBox _search = new TextBox();
        private readonly DateTimePicker _from = new DateTimePicker();
        private readonly DateTimePicker _to = new DateTimePicker();
        private readonly DataGridView _grid = new DataGridView();

        public SalesHistoryView()
        {
            BackColor = ProtoTheme.ContentBg;
            AutoScroll = true;
            Width = 1170; Height = 700;
            Build();
        }

        private void Build()
        {
            var heading = ProtoTheme.Label("Sales History", 20f, true, ProtoTheme.TextMain);
            heading.Size = new Size(240, 30); heading.Location = new Point(0, 0);
            var sub = ProtoTheme.Subtitle("Browse all demo sales. Search by sale number or filter by date range.");
            sub.Size = new Size(640, 20); sub.Location = new Point(0, 30);

            _search.Font = ProtoTheme.FontFor(10f);
            _search.BorderStyle = BorderStyle.FixedSingle;
            _search.Location = new Point(0, 62); _search.Size = new Size(260, 32);
            _search.TextChanged += (s, e) => Filter();

            var fromL = ProtoTheme.Label("From", 9f, false, ProtoTheme.TextSecondary);
            fromL.SetBounds(280, 66, 44, 20);
            _from.Format = DateTimePickerFormat.Short;
            _from.Location = new Point(318, 62); _from.Width = 110;
            var toL = ProtoTheme.Label("To", 9f, false, ProtoTheme.TextSecondary);
            toL.SetBounds(448, 66, 30, 20);
            _to.Format = DateTimePickerFormat.Short;
            _to.Location = new Point(476, 62); _to.Width = 110;
            _from.Value = DateTime.Now.AddDays(-30);
            _to.Value = DateTime.Now;
            _from.ValueChanged += (s, e) => Filter();
            _to.ValueChanged += (s, e) => Filter();

            var reprint = ProtoTheme.SecondaryButton("Reprint Receipt", 130, 38); reprint.Location = new Point(620, 60);
            reprint.Click += (s, e) => new DemoDialog("Reprint Receipt", "The receipt would be re-printed here.\n\n(Demo only \u2014 no printer is used.)").ShowDialog(ParentForm);
            var detail = ProtoTheme.AccentButton("Open Sale Details", 150, 38); detail.Location = new Point(760, 60);
            detail.Click += (s, e) => ShowDetail();

            ProtoTheme.StyleGrid(_grid);
            _grid.Location = new Point(0, 114); _grid.Size = new Size(1150, 560);
            _grid.Columns.Add("num", "Sale #");
            _grid.Columns.Add("date", "Date");
            _grid.Columns.Add("items", "Items");
            _grid.Columns.Add("total", "Total");
            _grid.Columns.Add("payment", "Payment");
            _grid.Columns.Add("status", "Status");
            _grid.Columns["num"].FillWeight = 80;
            _grid.Columns["date"].FillWeight = 120;
            _grid.Columns["items"].FillWeight = 70;
            _grid.Columns["total"].FillWeight = 80;
            _grid.Columns["payment"].FillWeight = 70;
            _grid.Columns["status"].FillWeight = 70;
            _grid.CellFormatting += StyleStatus;
            _grid.CellDoubleClick += (s, e) => ShowDetail();

            Controls.Add(detail); Controls.Add(reprint); Controls.Add(_grid);
            Controls.Add(_to); Controls.Add(toL); Controls.Add(_from); Controls.Add(fromL);
            Controls.Add(_search); Controls.Add(sub); Controls.Add(heading);

            Filter();
        }

        private void Filter()
        {
            string q = _search.Text.Trim();
            DateTime from = _from.Value.Date;
            DateTime to = _to.Value.Date.AddDays(1);
            _grid.Rows.Clear();
            foreach (var s in DemoStore.Sales)
            {
                if (s.When < from || s.When >= to) continue;
                if (q.Length > 0 && s.Number.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                int it = 0; foreach (var i in s.Items) it += i.Quantity;
                _grid.Rows.Add(s.Number, s.When.ToString("dd/MM/yyyy HH:mm"), it + " items",
                    s.Total.ToString("N2"), s.Payment, s.Status);
            }
        }

        private void ShowDetail()
        {
            if (_grid.CurrentRow == null) return;
            string num = _grid.CurrentRow.Cells["num"].Value.ToString();
            var sale = DemoStore.Sales.Find(x => x.Number == num);
            if (sale == null) return;
            string msg = "Sale " + sale.Number + "  \u2022  " + sale.When.ToString("dd/MM/yyyy HH:mm") + "\n\n";
            foreach (var i in sale.Items)
                msg += i.Product + "   x" + i.Quantity + "   " + i.Total.ToString("N2") + "\n";
            msg += "\nTotal: " + sale.Total.ToString("N2") + "   \u2022   Payment: " + sale.Payment;
            new DemoDialog("Sale Details", msg).ShowDialog(ParentForm);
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
