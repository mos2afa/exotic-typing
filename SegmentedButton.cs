using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CustomControls
{
    /// <summary>
    /// Some functions are created using AI.
    /// </summary>
    public class SegmentedButton : Panel
    {
        [Category("Misc")]
        public event EventHandler SelectedIndexChanged;

        private int _selectedIndex = 0;

        private string[] _items = {"Off","On" };

        public SegmentedButton()
        {
            DoubleBuffered = true;
        }

        #region Properties

        [DefaultValue(0)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (_selectedIndex == value) return;

                _selectedIndex = value;
                UpdateButtons();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design",
                typeof(System.Drawing.Design.UITypeEditor))]
        public string[] Items
        {
            get => _items;
            set
            {
                _items = value ?? Array.Empty<string>();

                if (IsHandleCreated)
                {
                    Build();
                    Invalidate();
                }
            }
        }

        public string SelectedItem
        {
            get => (_items.Length > 0 && _selectedIndex >= 0 && _selectedIndex < _items.Length)
                   ? _items[_selectedIndex]
                   : null;
            set
            {
                int index = Array.IndexOf(_items, value);
                if (index >= 0)
                    SelectedIndex = index;
            }
        }

        private Color _selectedColor = Color.FromArgb(255, 0, 128);

        [DefaultValue(typeof(Color), "255,0,128")]
        public Color SelectedColor
        {
            get => _selectedColor;
            set
            {
                if (_selectedColor == value) return;

                _selectedColor = value;
                UpdateButtons();
                Invalidate();
            }
        }

        private Color _notSelectedColor = Color.FromArgb(0, 0, 0);


        [DefaultValue(typeof(Color), "0, 0, 0")]

        public Color NotSelectedColor
        {
            get => _notSelectedColor;
            set
            {
                if (_notSelectedColor == value) return;

                _notSelectedColor = value;
                UpdateButtons();
                Invalidate();
            }
        }

        private Color _foreColor = Color.White;

        [DefaultValue(typeof(Color), "255, 255, 255")]
        public override Color ForeColor
        {
            get => _foreColor;
            set
            {
                if (_foreColor == value) return;

                _foreColor = value;
                UpdateButtons();
                Invalidate();
            }
        }


        [DefaultValue(6)]
        public int SegmentSpacing { get; set; } = 6;

        [DefaultValue(15)]
        public int CornerRadius { get; set; } = 15;

        #endregion

        #region Control Lifecycle

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            Build();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (IsHandleCreated)
                Build();
        }

        #endregion

        #region Build / Update

        public void Select(string value)
        {
            SelectedItem = value;
        }

        private void Build()
        {
            SuspendLayout();
            Controls.Clear();

            if (_items.Length == 0 || Width <= 0 || Height <= 0)
            {
                ResumeLayout();
                return;
            }

            int totalSpacing = SegmentSpacing * (_items.Length - 1);
            int buttonWidth = (Width - totalSpacing) / _items.Length;

            for (int i = 0; i < _items.Length; i++)
            {
                int index = i;

                var btn = new CustomButton
                {
                    Text = _items[i],
                    CornerRadius = CornerRadius,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = NotSelectedColor,
                    ForeColor = this.ForeColor,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", this.Font.Size, FontStyle.Bold),
                    Size = new Size(buttonWidth, Height),
                    Location = new Point(i * (buttonWidth + SegmentSpacing), 0),
                    TabStop = false
                };


                btn.FlatAppearance.BorderSize = 0;
                btn.Region = new Region(CreateRoundRectangle(btn.ClientRectangle, CornerRadius));

                btn.Click += (s, e) => SelectedIndex = index;

                Controls.Add(btn);
            }

            UpdateButtons();
            ResumeLayout();
        }

        private void UpdateButtons()
        {
            if (Controls.Count == 0)
                return;

            if (SelectedIndex < 0 || SelectedIndex >= Controls.Count)
                _selectedIndex = 0;

            foreach (Control c in Controls)
            {
                c.BackColor = NotSelectedColor;
                c.ForeColor = ForeColor;
            }

            Controls[_selectedIndex].BackColor = SelectedColor;
        }

        #endregion

        #region Helpers

        class CustomButton : Button
        {
            public int CornerRadius { get; set; } = 15;

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = ClientRectangle;
                rect.Width--;
                rect.Height--;

                using (GraphicsPath path = CreateRoundRectangle(rect, CornerRadius))
                {
                    using (SolidBrush brush = new SolidBrush(BackColor))
                        e.Graphics.FillPath(brush, path);

                    using (Pen p = new Pen(Color.FromArgb(40, Color.Black)))
                        e.Graphics.DrawPath(p, path);

                    Region = new Region(path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    rect,
                    ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }

            private GraphicsPath CreateRoundRectangle(Rectangle rect, int radius)
            {
                int d = radius * 2;
                var path = new GraphicsPath();

                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                return path;
            }
        }


        private GraphicsPath CreateRoundRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int r = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();

            return path;
        }

        #endregion
    }
}