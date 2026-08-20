using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryCashier.Presentation.Prototype.Controls
{
    /// <summary>
    /// A dashboard KPI card: caption, prominent value, optional sub-line.
    /// </summary>
    public sealed class StatCard : UserControl
    {
        public StatCard(string caption, string value, Color accent, string sub = "")
        {
            Width = 262; Height = 118;
            BackColor = Color.Transparent;

            var card = new CardPanel { Location = new Point(0, 6), Size = new Size(262, 112) };
            var bar = new Panel { Location = new Point(0, 0), Size = new Size(262, 4), BackColor = accent };
            var cap = new Label
            {
                Text = caption.ToUpperInvariant(),
                Font = ProtoTheme.FontFor(8.5f, FontStyle.Bold),
                ForeColor = accent,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            cap.SetBounds(18, 18, 230, 16);
            var val = new Label
            {
                Text = value,
                Font = ProtoTheme.FontFor(27f, FontStyle.Bold),
                ForeColor = ProtoTheme.TextMain,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            val.SetBounds(16, 38, 232, 38);

            card.Controls.Add(bar);
            card.Controls.Add(val);
            card.Controls.Add(cap);

            if (!String.IsNullOrEmpty(sub))
            {
                var s = ProtoTheme.Label(sub, 8.5f, false, ProtoTheme.TextSecondary);
                s.SetBounds(18, 84, 228, 18);
                card.Controls.Add(s);
            }

            Controls.Add(card);
        }
    }
}
