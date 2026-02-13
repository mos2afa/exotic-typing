using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Typing_Test.UI.Custom_Controls
{
    public class ToastNotification:RoundedTextBox
    {
        public ToastNotification()
        {
            Radius = 20;
            ForeColor = Color.White;
            Padding = new Padding(15, 0, 0, 0);
            Anchor = AnchorStyles.Right | AnchorStyles.Top;
            TabStop = false;
            Visible = false;

            Cursor = Cursors.Hand;
            tb.Cursor = Cursors.Hand;
            tb.Click += (e, m) => Hide();
        }

        protected override void OnClick(EventArgs e)
        {
            Hide();
        }

        public void Notify(string Text, Color BackColor, int FontSize = 20, int MillisecondsInterval = 3000)
        {
            Font = new Font(Font.FontFamily, FontSize);

            // Calculate the size of the text to adjust the size of the ToastNotification control accordingly.
            using (var g = CreateGraphics())
            {
                SizeF textSize = g.MeasureString(Text, Font);
                int padding = 20;
                Width = (int)textSize.Width + padding;
                Height = (int)textSize.Height + padding + 50;
            }

            int x = Parent.ClientSize.Width - Width - 10;
            int y = 10;
            this.Location = new Point(x, y);
            this.BackColor = BackColor;
            this.BorderColor = BackColor;
            this.FocusColor = BackColor;
            this.Text = Text;

            BringToFront();
            Show();

            Timer timer = new Timer { Interval = MillisecondsInterval }; // 3 seconds
            timer.Tick += (s, e) =>
            {
                Hide();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}
