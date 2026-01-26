using CustomControls;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Presentation;
using System;
using System.Drawing;
using System.IO;
using System.Net.Configuration;
using System.Windows.Forms;
using static Typing_Test.AppSettings;
using Control = System.Windows.Forms.Control;

namespace Typing_Test
{
    public partial class TypingTest
    {
        private void LoadSettings(AppSettings settings)
        {
            LoadColorsSettings(settings);

            pnlKeyboard.Visible = settings.KeyboardState != enKeyboardState.Off;
            sbtnKeyboard.Select(settings.KeyboardState.ToString());

            tbLiveWPM.Visible = settings.LiveWPM;
            sbtnLiveWPM.Select(settings.LiveWPM ? "On" : "Off");

            sbtnQuickRestart.Select(settings.QuickRestart.ToString());

            if (settings.QuickRestart != enQuickRestart.Off)
                btnRestart.Hide();

            sbtnTypeBarVisible.Select(settings.TypeBarVisible ? "On" : "Off");

            if (settings.TypeBarVisible)
                ShowTypeBar();
            else
                HideTypeBar();

            if (settings.Mode.ToString().Contains("Time"))
                PerformBtnTimeClick(settings.Mode);
            else
                PerformBtnWordsClick(settings.Mode);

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
            UpdateMainColor(color(settings.SelectColor));

            this.BackColor = color(settings.FormBackColor);
            rtbWords.ForeColor = color(settings.FontColor);
            tbType.ForeColor = color(settings.TypeBarColor);

            UpdateFontColor(rtbWords.ForeColor);

            tbLiveWPM.ForeColor = color(settings.CountersColor);
        }

        void UpdateFontColor(Color NewColor)
        {
            sbtnMode.ForeColor = NewColor;
            sbtnTimeModes.ForeColor = NewColor;
            sbtnWordsModes.ForeColor = NewColor;

            foreach (Label lbl in pnlKeyboard.Controls)
                lbl.ForeColor = NewColor;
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
            ResetTest();
        }

        private void OpenSettingsIfNotOpened()
        {
            if (tabs.SelectedTab == tabSettings)
                return;

            tabs.SelectTab(tabSettings);

            ResetTest(true);

            flpnlSettings.AutoScrollPosition = new Point(0, 0);
        }

        private void UpdateColorButtons()
        {
            clrbtnBack.SelectedColor = color(Settings.FormBackColor);
            clrbtnFont.SelectedColor = color(Settings.FontColor);
            clrbtnTypeBarFont.SelectedColor = color(Settings.TypeBarColor);
            clrbtnCurrentWord.SelectedColor = color(Settings.CurrentWordColor);
            clrbtnCorrectWord.SelectedColor = color(Settings.CorrectWordColor);
            clrbtnWrongWord.SelectedColor = color(Settings.WrongWordColor);
            clrbtnCounters.SelectedColor = color(Settings.CountersColor);
            clrbtnMain.SelectedColor = color(Settings.SelectColor);
            clrbtnKeyhighlight.SelectedColor = color(Settings.KeyHighlightColor);
        }

        private bool ImportSettingsFromClipBoard()
        {
            string jsonString = Clipboard.GetText();

            try
            {
                Settings = AppSettings.Deserialize(jsonString);

                AppSettings.SaveToFile(Settings);

                LoadSettings(Settings);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void ExportSettingsFromClipBoard()
        {
            UpdateSettingsObject(Settings);

            string jsonString = AppSettings.Serialize(Settings);

            Clipboard.SetText(jsonString);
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
