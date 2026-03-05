using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Typing_Test.UI.Custom_Controls
{
    public class ToastNotification : RoundedTextBox
    {
        private static readonly List<ToastNotification> ActiveToasts = new List<ToastNotification>();
        private static Control _parentContainer;
        private Timer _timer;
        private Timer _animationTimer;
        private int _targetY;
        private const int ANIMATION_SPEED = 20; // Pixels per animation tick
        private const int ANIMATION_INTERVAL = 10; // Milliseconds between animation ticks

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
            ReadOnly = true;
            tb.ReadOnly = true;
            tb.Click += (e, m) => HideToast();
        }

        // Static method to show a notification (creates a new instance automatically)
        public static void Show(Control parent, string text, Color backColor, int fontSize = 20, int millisecondsInterval = 3000)
        {
            _parentContainer = parent;

            var toast = new ToastNotification();
            parent.Controls.Add(toast);
            toast.Notify(text, backColor, fontSize, millisecondsInterval);
        }

        /// <summary>
        /// Removes all active toast notifications immediately
        /// </summary>
        public static void ClearAll()
        {
            // Create a copy to avoid modification during iteration
            var toastsToRemove = new List<ToastNotification>(ActiveToasts);

            foreach (var toast in toastsToRemove)
            {
                if (toast != null)
                {
                    toast.HideToast();
                }
            }

            ActiveToasts.Clear();
        }

        protected override void OnClick(EventArgs e)
        {
            HideToast();
        }

        public void Notify(string text, Color backColor, int fontSize = 20, int millisecondsInterval = 3000)
        {
            Font = new Font(Font.FontFamily, fontSize);

            // Calculate the size of the text to adjust the size of the ToastNotification control accordingly.
            using (var g = CreateGraphics())
            {
                SizeF textSize = g.MeasureString(text, Font);
                int padding = 20;
                Width = (int)textSize.Width + padding;
                Height = (int)textSize.Height + padding + 50;
            }

            this.BackColor = backColor;
            this.BorderColor = backColor;
            this.FocusColor = backColor;
            this.Text = text;

            // If this toast is already active, remove it first to re-add at top
            if (ActiveToasts.Contains(this))
            {
                ActiveToasts.Remove(this);
            }

            // Set initial position at the top right before showing
            if (Parent != null)
            {
                int margin = 10;
                int x = Parent.ClientSize.Width - Width - margin;
                Location = new Point(x, margin);
            }

            // Insert at the beginning of the list (top position)
            ActiveToasts.Insert(0, this);

            // Show this toast first
            BringToFront();
            Visible = true;

            // Then reposition all other toasts (this will push them down)
            RepositionAllToasts();

            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }

            _timer = new Timer { Interval = millisecondsInterval };
            _timer.Tick += (s, e) =>
            {
                HideToast();
            };
            _timer.Start();
        }

        private void HideToast()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }

            if (_animationTimer != null)
            {
                _animationTimer.Stop();
                _animationTimer.Dispose();
                _animationTimer = null;
            }

            Visible = false;
            ActiveToasts.Remove(this);
            RepositionAllToasts();

            // Remove from parent and dispose
            if (Parent != null)
            {
                Parent.Controls.Remove(this);
            }
            Dispose();
        }

        private static void RepositionAllToasts()
        {
            if (ActiveToasts.Count == 0) return;

            int margin = 10;
            int y = margin;

            for (int i = 0; i < ActiveToasts.Count; i++)
            {
                var toast = ActiveToasts[i];
                if (toast.Parent == null) continue;

                int newX = toast.Parent.ClientSize.Width - toast.Width - margin;
                int newY = y;

                // Only animate toasts that aren't already at their target position
                if (toast.Location.X != newX || toast.Location.Y != newY)
                {
                    toast.AnimateToPosition(newX, newY);
                }

                y += toast.Height + margin;
            }
        }

        private void AnimateToPosition(int targetX, int targetY)
        {
            _targetY = targetY;

            // Stop existing animation if any
            if (_animationTimer != null)
            {
                _animationTimer.Stop();
                _animationTimer.Dispose();
            }

            // If already at target position, just set it
            if (Location.Y == targetY && Location.X == targetX)
            {
                Location = new Point(targetX, targetY);
                return;
            }

            _animationTimer = new Timer { Interval = ANIMATION_INTERVAL };
            _animationTimer.Tick += (s, e) =>
            {
                int currentY = Location.Y;
                int currentX = Location.X;

                // Calculate distance to target
                int distanceY = _targetY - currentY;
                int distanceX = targetX - currentX;

                // Move towards target
                if (Math.Abs(distanceY) <= ANIMATION_SPEED && Math.Abs(distanceX) <= ANIMATION_SPEED)
                {
                    // Close enough, snap to target
                    Location = new Point(targetX, _targetY);
                    _animationTimer.Stop();
                    _animationTimer.Dispose();
                    _animationTimer = null;
                }
                else
                {
                    // Move incrementally
                    int newY = currentY + Math.Sign(distanceY) * Math.Min(ANIMATION_SPEED, Math.Abs(distanceY));
                    int newX = currentX + Math.Sign(distanceX) * Math.Min(ANIMATION_SPEED, Math.Abs(distanceX));
                    Location = new Point(newX, newY);
                }
            };

            _animationTimer.Start();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent != null && !Parent.Controls.Contains(this))
            {
                Parent.Controls.Add(this);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Dispose();
                }
                if (_animationTimer != null)
                {
                    _animationTimer.Stop();
                    _animationTimer.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}