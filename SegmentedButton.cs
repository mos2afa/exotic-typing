using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CustomControls
{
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

        [DefaultValue(typeof(Color), "255,0,128")]
        public Color SelectedColor { get; set; } = Color.FromArgb(255, 0, 128);

        [DefaultValue(typeof(Color), "30,36,66")]
        public Color NotSelectedColor { get; set; } = Color.FromArgb(30, 36, 66);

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

                var btn = new Button
                {
                    Text = _items[i],
                    FlatStyle = FlatStyle.Flat,
                    BackColor = NotSelectedColor,
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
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
                c.BackColor = NotSelectedColor;

            Controls[_selectedIndex].BackColor = SelectedColor;
        }

        #endregion

        #region Helpers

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