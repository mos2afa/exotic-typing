using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Typing_Test
{
    public class RoundedTextBox : Control
    {
        protected TextBox tb;

        public Color FocusColor { get; set; } = Color.DodgerBlue;
        public Color BorderColor { get; set; } = Color.Gray;
        public int BorderSize { get; set; } = 2;
        public int Radius { get; set; } = 15;

        public new Color BackColor
        {
            get
            {
                return tb.BackColor;
            }
            set
            {
                tb.BackColor = value;
            }
        }
        public new Color ForeColor
        {
            get
            {
                return tb.ForeColor;
            }
            set
            {
                tb.ForeColor = value;
            }
        }

        public override string Text { get => tb?.Text ?? ""; set { if (tb != null) tb.Text = value; } }
        public bool ReadOnly { get => tb?.ReadOnly ?? false; set { if (tb != null) tb.ReadOnly = value; } }

        public RoundedTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            tb = new TextBox
            {
                BackColor = Color.Black,
                ForeColor = Color.DodgerBlue,
                BorderStyle = BorderStyle.None,
                Multiline = false,
                ScrollBars = ScrollBars.None,
                Dock = DockStyle.None,
            };

            tb.GotFocus += (s, e) => Invalidate();
            tb.LostFocus += (s, e) => Invalidate();

            Controls.Add(tb);
            Size = new Size(200, 40);

            this.TabStop = false;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (tb == null) return;

            int tbHeight = TextRenderer.MeasureText("Hg", tb.Font).Height + 4; // normal height

            int tbWidth = Width - Padding.Left - Padding.Right - BorderSize * 2;

            // Shift TextBox UP by the extra space, so bottom has empty padding
            tb.Location = new Point(Padding.Left + BorderSize, (Height - tbHeight) / 2);
            tb.Size = new Size(tbWidth, tbHeight); // increase height for padding
        }



        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = ClientRectangle; rect.Width--; rect.Height--;
            int r = Math.Min(Radius, Height / 2);

            using (GraphicsPath path = GetRoundedRectPath(rect, r))
            using (Pen pen = new Pen(tb.Focused ? FocusColor : BorderColor, BorderSize))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Forward events
        public new event EventHandler TextChanged { add { if (tb != null) tb.TextChanged += value; } remove { if (tb != null) tb.TextChanged -= value; } }
        public new event KeyEventHandler KeyDown { add { if (tb != null) tb.KeyDown += value; } remove { if (tb != null) tb.KeyDown -= value; } }
        public new void Focus() => tb.Focus();
    }
}
