using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Typing_Test;

namespace CustomControls
{
    /// <summary>
    /// Some functions are created using AI.
    /// </summary>
    public class ColorButton : Button
    {
        static ColorDialog cdChangeColor = new ColorDialog();

        private Color _selectedColor = Color.DodgerBlue;
        private float _colorBoxRatio = 0.25f;

        [Category("Misc")]
        [Description("The color displayed in the box.")]
        public Color SelectedColor
        {
            get => _selectedColor;
            set 
            {
                if (_selectedColor != value)
                {
                    _selectedColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Misc")]
        [Description("The ratio of the button width taken by the color box (0.1 to 1.0).")]
        [DefaultValue(0.25f)]
        public float ColorBoxRatio
        {
            get => _colorBoxRatio;
            set
            {
                // Clamp the value between 10% and 100% to prevent layout breaking
                _colorBoxRatio = Math.Max(0.1f, Math.Min(1.0f, value));
                UpdatePadding();
                Invalidate();
            }
        }

        public ColorButton()
        {
            Font = new Font(Font.FontFamily, 18);
            TextAlign = ContentAlignment.MiddleLeft;

            Cursor = Cursors.Hand;

            this.ResizeRedraw = true;
            UpdatePadding();
        }

        private void UpdatePadding()
        {
            // Set the right padding based on the ratio
            int paddingSize = (int)(this.Width * _colorBoxRatio);
            this.Padding = new Padding(0, 0, paddingSize, 0);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdatePadding();
        }

        protected override void OnClick(EventArgs e)
        {
            SelectedColor = UpdateColor(SelectedColor);

            base.OnClick(e);
        }

        private Color UpdateColor(Color initialColor)
        {
            cdChangeColor.Color = initialColor;
            cdChangeColor.FullOpen = true;

            if (cdChangeColor.ShowDialog() == DialogResult.OK)
            {
                return cdChangeColor.Color;
            }

            return initialColor;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            Graphics g = pevent.Graphics;

            // 1. Calculate the dynamic box width
            int boxWidth = (int)(this.Width * _colorBoxRatio);

            Rectangle colorRect = new Rectangle(
                this.Width - boxWidth + 3,
                3,
                boxWidth - 6,
                this.Height - 6
            );

            // 3. Draw the color
            if (colorRect.Width > 0 && colorRect.Height > 0)
            {
                using (SolidBrush brush = new SolidBrush(_selectedColor))
                {
                    g.FillRectangle(brush, colorRect);
                }

                // 4. Draw a subtle border around the box
                using (Pen pen = new Pen(Color.FromArgb(100, Color.Gray)))
                {
                    g.DrawRectangle(pen, colorRect);
                }
            }
        }
    }
}