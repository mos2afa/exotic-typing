using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Typing_Test.AppSettingsHelper;

namespace Typing_Test
{
    public partial class TypingTest
    {
        private void ToggleFullScreen()
        {
            if (this.FormBorderStyle == FormBorderStyle.Fixed3D)
            {
                this.WindowState = FormWindowState.Normal; // If this line be removed, there would be a glitch.
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                rtbWords.ZoomFactor += 0.25f;
            }
            else if (this.FormBorderStyle == FormBorderStyle.None)
            {
                this.FormBorderStyle = FormBorderStyle.Fixed3D;
                rtbWords.ZoomFactor -= 0.25f;
            }

            Settings.FormBorderStyle = this.FormBorderStyle;
        }

        void ToggleSettings()
        {
            if (InTestArea())
                OpenSettings();
            else if (tabs.SelectedTab == tabSettings)
                btnTyping_Click(null, null);
        }

        private void UpdateSelectionColorButtons()
        {
            if (Test.Mode.IsTimeMode())
            {
                sbtnMode.SelectedColor = color(Settings.MainColor);
                sbtnTimeModes.SelectedColor = color(Settings.MainColor);
            }
            else
            {
                sbtnMode.SelectedColor = color(Settings.MainColor);
                sbtnWordsModes.SelectedColor = color(Settings.MainColor);
            }
        }

        private void PerformBtnTimeClick(enMode Mode = enMode.Time15)
        {
            Settings.Mode = Mode;
            Test.Mode = Mode;

            sbtnMode.Select("time");
            sbtnTimeModes.Select(((short)Mode).ToString());

            tbTimer.Show();
            tbWordsCounter.Hide();

            NumberOfWords = 1000;

            sbtnTimeModes.BringToFront();

            ChangeNumberOfSeconds(Mode);
        }

        private void PerformBtnWordsClick(enMode Mode = enMode.Words10)
        {
            Settings.Mode = Mode;
            Test.Mode = Mode;

            sbtnMode.Select("words");
            sbtnWordsModes.Select(((short)Mode).ToString());

            tbTimer.Hide();
            tbWordsCounter.Show();

            NumberOfSeconds = short.MaxValue;

            sbtnWordsModes.BringToFront();

            ChangeNumberOfWords(Mode);
        }
        void SelectMode(enMode NewMode)
        {
            if (NewMode.IsTimeMode())
                PerformBtnTimeClick(NewMode);
            else
                PerformBtnWordsClick(NewMode);
        }
        void MoveTo(TabPage targetPage)
        {
            if (targetPage == tabTyping)
            {
                tabs.SelectTab(tabTyping);
                ResetTest(true);
                tbType.ReadOnly = false;
                tbType.Focus();
            }
            else
            {
                tabs.SelectTab(targetPage);
                tbType.ReadOnly = true;

                if (!(tabs.SelectedTab == tabResult))
                    ResetCounters();
            }
        }

        private void PerformBtnRestartClick()
        {
            IsTestCompleted = false;
            MoveTo(tabTyping);

            ResetTest();
        }

        public void HighLightNextCharacter()
        {
            if (NextKey != Keys.None && KeyboardDictionary.ContainsKey(NextKey))
            {
                KeyboardDictionary[NextKey].BackColor = color(Settings.KeyHighlightColor);
            }

            if (KeyboardDictionary.TryGetValue(CurrentKey, out Label l) && NextKey != CurrentKey)
            {
                l.BackColor = this.BackColor;
            }

            CurrentKey = NextKey;
        }

        public void HighLightReactCharacter(Label lbl)
        {
            lbl.BackColor = color(Settings.KeyHighlightColor);
            
            Timer t = new Timer();
            t.Interval = Settings.KeyHighlightDuration;
            t.Tick += (s, args) =>
            {
                lbl.BackColor = this.BackColor;
            
                t.Stop();
                t.Dispose();
            };
            
            t.Start();
        }

        private void ResetKeyboard()
        {
            foreach (Label label in pnlKeyboard.Controls)
                label.BackColor = this.BackColor;
        }

        private void PerformMouseDown(object sender, MouseEventArgs e)
        {
            e = null;
            this.ActiveControl = tbType;
        }

        void Notify(string Text, Color BackColor, int FontSize = 20, int MillisecondsInterval = 3000)
        {
            UI.Custom_Controls.ToastNotification.Show(this,Text, BackColor, FontSize, MillisecondsInterval);
        }

        private void CustomizeToolTip(float FontSize = 16)
        {
            // Enable custom drawing
            toolTip.OwnerDraw = true;

            toolTip.Draw += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", FontSize, FontStyle.Bold)) // larger font
                {
                    m.Graphics.FillRectangle(new SolidBrush(toolTip.BackColor), m.Bounds);
                    m.Graphics.DrawString(m.ToolTipText, f, new SolidBrush(toolTip.ForeColor), m.Bounds);
                }
            };

            toolTip.Popup += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", FontSize, FontStyle.Bold))
                {
                    Size size = TextRenderer.MeasureText(toolTip.GetToolTip(m.AssociatedControl), f);
                    m.ToolTipSize = new Size(size.Width - 6, size.Height + 10);
                }
            };
        }


        void ShowToolTip(string Text,Control Control,int X, int Y)
        {
            toolTip.ForeColor = Control.ForeColor;
            toolTip.BackColor = Control.BackColor;
            toolTip.Show(Text, Control, X, Y);
        }

        private void ShowTypeBar()
        {
            tbType.Location = new System.Drawing.Point(btnRestart.Location.X - tbType.Size.Width - 5, btnRestart.Location.Y);
        }

        private void HideTypeBar()
        {
            tbType.Location = new System.Drawing.Point(-1000, -1000);
        }

        private void ShowModsButtons()
        {
            sbtnMode.Show();

            sbtnTimeModes.Show();
            sbtnWordsModes.Show();
        }

        private void HideModsButtons()
        {
            sbtnMode.Hide();

            sbtnTimeModes.Hide();
            sbtnWordsModes.Hide();
        }

        public void ChangeCountersFontColor(Color TargetColor)
        {
            tbTimer.ForeColor = TargetColor;
            tbLiveWPM.ForeColor = TargetColor;
            tbWordsCounter.ForeColor = TargetColor;

            toolTip.ForeColor = TargetColor;

            tabResult.Controls.OfType<RichTextBox>().ToList().ForEach(rtb => rtb.ForeColor = TargetColor);

            pbBest.BackColor = TargetColor;
        }

        public void ChangeCountersBackColor(Color TargetColor)
        {
            tbTimer.BackColor = TargetColor;
            tbLiveWPM.BackColor = TargetColor;
            tbWordsCounter.BackColor = TargetColor;

            toolTip.BackColor = TargetColor;

            tabResult.Controls.OfType<RichTextBox>().ToList().ForEach(rtb => rtb.BackColor = TargetColor);
        }

        private void ChangeSomeColorsAccordingToFormBackColor()
        {
            tbLiveWPM.BackColor = this.BackColor;

            pnlKeyboard.Controls.OfType<Label>().ToList().ForEach(lbl => lbl.BackColor = this.BackColor);
            tabs.TabPages.OfType<TabPage>().ToList().ForEach(p => p.BackColor = this.BackColor);
            flpnlProfile.Controls.OfType<Control>().ToList().ForEach(gb => gb.BackColor = this.BackColor);
            flpnlSettings.Controls.OfType<Control>().ToList().ForEach(p => p.BackColor = this.BackColor);

            flpnlSettings.BackColor = this.BackColor;
            flpnlProfile.BackColor = this.BackColor;
            pnlKeyboard.BackColor = this.BackColor;
            rtbWords.BackColor = this.BackColor;
            tbType.BackColor = this.BackColor;
            cbLanguage.BackColor = this.BackColor;
            btnRestart.BackColor = this.BackColor;
            btnRepeat.BackColor = this.BackColor;

            sbtnMode.BackColor = this.BackColor;
            sbtnTimeModes.BackColor = this.BackColor;
            sbtnWordsModes.BackColor = this.BackColor;

            sbtnMode.NotSelectedColor = this.BackColor;
            sbtnTimeModes.NotSelectedColor = this.BackColor;
            sbtnWordsModes.NotSelectedColor = this.BackColor;
        }
    }
}
