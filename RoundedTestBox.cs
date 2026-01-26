using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RoundedTextBox
{
    public class RoundedTextBox : UserControl
    {
        private TextBox tb;
        private int _lastHeight;

        public Color FocusColor { get; set; } = Color.DodgerBlue;
        public Color BorderColor { get; set; } = Color.DodgerBlue;
        public int BorderSize { get; set; } = 2;
        public int Radius { get; set; } = 15;

        public override string Text
        {
            get { return tb.Text; }
            set { tb.Text = value; }
        }

        public RoundedTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = Color.White;
            Padding = new Padding(10);

            tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.Dock = DockStyle.Fill;
            tb.Multiline = false;

            tb.GotFocus += delegate { Invalidate(); };
            tb.LostFocus += delegate { Invalidate(); };

            Controls.Add(tb);
            Size = new Size(200, 40);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Height <= 0 || Height == _lastHeight)
                return;

            _lastHeight = Height;

            float newSize = Height * 0.45f;
            if (newSize < 8f)
                newSize = 8f;

            tb.Font = new Font(Font.FontFamily, newSize, Font.Style);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = Radius;
            if (radius > Height / 2)
                radius = Height / 2;

            Rectangle rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;

            using (GraphicsPath path = GetRoundedRectPath(rect, radius))
            using (Pen pen = new Pen(tb.Focused ? FocusColor : BorderColor, BorderSize))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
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
    }
}
