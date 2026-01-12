using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using DocumentFormat.OpenXml.Presentation;
using Control = System.Windows.Forms.Control;
using static Typing_Test.AppSettings;
using CustomControls;
using System.Net.Configuration;

namespace Typing_Test
{
    public partial class TypingTest
    {
        private void LoadSettings(AppSettings settings)
        {
            LoadColorsSettings(settings);

            UpdateSelectionColorButtons();

            pnlKeyboard.Visible = settings.KeyboardState != KeyboardState.Off;
            sbtnKeyboard.Select(settings.KeyboardState.ToString());

            tbLiveWPM.Visible = settings.LiveWPM;
            sbtnLiveWPM.Select(settings.LiveWPM ? "On" : "Off");

            sbtnQuickRestart.Select(settings.QuickRestart.ToString());

            if (settings.QuickRestart != QuickRestart.Off)
                btnRestart.Hide();

            sbtnTypeBarVisible.Select(settings.TypeBarVisible ? "On" : "Off");

            if (settings.TypeBarVisible)
                tbType.Location = new Point(btnRestart.Location.X - tbType.Size.Width - 5, btnRestart.Location.Y);
            else
                tbType.Location = new Point(-1000, -1000);
            
            sbtnMode.SelectedColor = color(settings.SelectColor);
            sbtnWordsModes.SelectedColor = color(settings.SelectColor);
            sbtnTimeModes.SelectedColor = color(settings.SelectColor);

            LoadWindowStateSettings(settings);

            LoadFormBorderStyleSettings(settings);

            cbLanguage.SelectedItem = settings.SelectedLanguage;
        }

        private void UpdateSettingsObject(AppSettings settings)
        {
            settings.FormBackColor = color(this.BackColor);
            settings.FontColor = color(rtbWords.ForeColor);
            settings.TypeBarColor = color(tbType.ForeColor);
            settings.CountersColor = color(tbTimer.ForeColor);

            settings.WindowState = this.WindowState; // Normal, Maximized, Minimized
            settings.FormBorderStyle = this.FormBorderStyle; // None, Fixed3D

            settings.SelectedLanguage = cbLanguage.SelectedItem.ToString();
        }

        private void LoadColorsSettings(AppSettings settings)
        {
            this.BackColor = color(settings.FormBackColor);
            rtbWords.ForeColor = color(settings.FontColor);
            tbType.ForeColor = color(settings.TypeBarColor);

            tbLiveWPM.ForeColor = color(settings.CountersColor);
        }

        private void LoadWindowStateSettings(AppSettings settings)
        {
            this.WindowState = settings.WindowState;
        }

        private void LoadFormBorderStyleSettings(AppSettings settings)
        {
            if (settings.FormBorderStyle == FormBorderStyle.Fixed3D)
            {
                this.FormBorderStyle = FormBorderStyle.Fixed3D;
            }
            else if (settings.FormBorderStyle == FormBorderStyle.None)
            {
                this.WindowState = FormWindowState.Normal; // If this line be removed, there would be a glitch.
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                rtbWords.ZoomFactor += 0.25f;
            }
        }

        private void ChangeCurrentLanguage(string Name)
        {
            string SelectedLanguage = Languages.GetLanguageWords(Name);
            AllLanguageWords = SelectedLanguage.Split(' ');
            RestartWords();
        }

        private void OpenSettingsIfNotOpened()
        {
            if (tabs.SelectedTab == tabSettings)
                return;

            ResetTest();

            tabs.SelectTab(tabSettings);

            flpnlSettings.AutoScrollPosition = new Point(0, 0);
        }

        private void UpdateColorButtons()
        {
            clrbtnBack.SelectedColor = color(settings.FormBackColor);
            clrbtnFont.SelectedColor = color(settings.FontColor);
            clrbtnTypeBarFont.SelectedColor = color(settings.TypeBarColor);
            clrbtnCurrentWord.SelectedColor = color(settings.CurrentWordColor);
            clrbtnCorrectWord.SelectedColor = color(settings.CorrectWordColor);
            clrbtnWrongWord.SelectedColor = color(settings.WrongWordColor);
            clrbtnCounters.SelectedColor = color(settings.CountersColor);
            clrbtnSelect.SelectedColor = color(settings.SelectColor);
            clrbtnKeyhighlight.SelectedColor = color(settings.KeyHighlightColor);
        }

        private void PerformBtnTimeClick()
        {
            if (Test.IsTimeMode()) return;

            Test.Mode = enMode.Time15;

            sbtnMode.Select("time");

            tbTimer.Show();
            tbWordsCounter.Hide();

            NumberOfWords = 1000;
            CurrentWords = new string[NumberOfWords];

            ResetTest();

            sbtnTimeModes.BringToFront();

            ChangeNumberOfSeconds(15);
        }

        private void PerformBtnWordsClick()
        {
            if (Test.IsWordsMode()) return;

            Test.Mode = enMode.Words10;

            sbtnMode.Select("words");

            tbTimer.Hide();
            tbWordsCounter.Show();

            NumberOfSeconds = short.MaxValue;

            ResetTest();

            sbtnWordsModes.BringToFront();

            ChangeNumberOfWords(10);
        }

        private void PerformBtnRestartClick()
        {
            IsTestCompleted = false;
            tabs.SelectTab(tabTyping);

            ResetTest();
        }

        private bool ImportSettingsFromClipBoard()
        {
            string jsonString = Clipboard.GetText();

            try
            {
                settings = AppSettings.Deserialize(jsonString);

                AppSettings.SaveToFile(settings);

                LoadSettings(settings);

                SetFirstWordColor();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void ExportSettingsFromClipBoard()
        {
            UpdateSettingsObject(settings);

            string jsonString = AppSettings.Serialize(settings);

            Clipboard.SetText(jsonString);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Override to process key commands for quick restart functionality

            const int WM_KEYDOWN = 0x100;

            bool isRepeat = ((msg.LParam.ToInt32() >> 30) & 1) == 1;

            bool isValidKey =
                (settings.QuickRestart == QuickRestart.Tab && keyData == Keys.Tab) ||
                (settings.QuickRestart == QuickRestart.Enter && keyData == Keys.Enter);

            if (msg.Msg == WM_KEYDOWN && isValidKey && !isRepeat)
            {
                PerformBtnRestartClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void PerformKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.W)
            {
                e.SuppressKeyPress = true;
                this.Close();
            }

            if (e.KeyCode == Keys.F11 || (e.Control && e.KeyCode == Keys.F))
            {
                e.SuppressKeyPress = true;
                ToggleFullScreen();
            }

            if (e.KeyCode == Keys.Escape)
            {
                OpenSettingsIfNotOpened();
            }

            CheckCapsLock();
        }

        private void CheckCapsLock()
        {
            if (System.Windows.Forms.Control.IsKeyLocked(Keys.CapsLock))
                rtbCapsLock.Show();
            else
                rtbCapsLock.Hide();
        }

        private void InitializeKeyboardDictionary()
        {
            KeyboardDictionary.Add(Keys.Space, lbSpace);

            KeyboardDictionary.Add(Keys.A, lbA);
            KeyboardDictionary.Add(Keys.B, lbB);
            KeyboardDictionary.Add(Keys.C, lbC);
            KeyboardDictionary.Add(Keys.D, lbD);
            KeyboardDictionary.Add(Keys.E, lbE);
            KeyboardDictionary.Add(Keys.F, lbF);
            KeyboardDictionary.Add(Keys.G, lbG);
            KeyboardDictionary.Add(Keys.H, lbH);
            KeyboardDictionary.Add(Keys.I, lbI);
            KeyboardDictionary.Add(Keys.J, lbJ);
            KeyboardDictionary.Add(Keys.K, lbK);
            KeyboardDictionary.Add(Keys.L, lbL);
            KeyboardDictionary.Add(Keys.M, lbM);
            KeyboardDictionary.Add(Keys.N, lbN);
            KeyboardDictionary.Add(Keys.O, lbO);
            KeyboardDictionary.Add(Keys.P, lbP);
            KeyboardDictionary.Add(Keys.Q, lbQ);
            KeyboardDictionary.Add(Keys.R, lbR);
            KeyboardDictionary.Add(Keys.S, lbS);
            KeyboardDictionary.Add(Keys.T, lbT);
            KeyboardDictionary.Add(Keys.U, lbU);
            KeyboardDictionary.Add(Keys.V, lbV);
            KeyboardDictionary.Add(Keys.W, lbW);
            KeyboardDictionary.Add(Keys.X, lbX);
            KeyboardDictionary.Add(Keys.Y, lbY);
            KeyboardDictionary.Add(Keys.Z, lbZ);

            KeyboardDictionary.Add(Keys.Oemcomma, lbComma);
            KeyboardDictionary.Add(Keys.OemPeriod, lbPeriod);
            KeyboardDictionary.Add(Keys.OemQuestion, lbSlash);

            KeyboardDictionary.Add(Keys.OemSemicolon, lbSemiColon);
            KeyboardDictionary.Add(Keys.OemQuotes, lbQuote);

            KeyboardDictionary.Add(Keys.OemOpenBrackets, lbOpenBracket);
            KeyboardDictionary.Add(Keys.OemCloseBrackets, lbCloseBracket);

        }
    }
}
