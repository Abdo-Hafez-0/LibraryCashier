using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype.Controls
{
    /// <summary>
    /// Lightweight bar chart for demo visuals only (no chart library).
    /// </summary>
    public sealed class BarChart : UserControl
    {
        private readonly List<string> _labels = new List<string>();
        private readonly List<decimal> _values = new List<decimal>();
        public Color BarColor = ProtoTheme.Accent;

        public BarChart()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        public void SetData(string[] labels, decimal[] values)
        {
            _labels.Clear(); _values.Clear();
            if (labels != null) _labels.AddRange(labels);
            if (values != null) _values.AddRange(values);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int n = _values.Count;
            if (n == 0) return;
            decimal max = 1;
            foreach (var v in _values) if (v > max) max = v;

            int plotH = Height - 26;
            int gap = 14;
            int bw = (Width - gap * (n + 1)) / n;
            if (bw < 8) bw = 8;

            for (int i = 0; i < n; i++)
            {
                int x = gap + i * (bw + gap);
                int h = (int)((decimal)plotH * (_values[i] / max));
                if (h > plotH) h = plotH;
                var rect = new Rectangle(x, plotH - h, bw, h);
                using (var b = new SolidBrush(BarColor))
                    g.FillRectangle(b, rect);

                using (var f = ProtoTheme.FontFor(8f))
                using (var tb = new SolidBrush(ProtoTheme.TextSecondary))
                {
                    var s = _labels[i];
                    var sf = new StringFormat { Alignment = StringAlignment.Center };
                    var lr = new Rectangle(x, plotH + 6, bw + gap, 16);
                    g.DrawString(s, f, tb, lr, sf);
                }
            }
        }
    }
}
