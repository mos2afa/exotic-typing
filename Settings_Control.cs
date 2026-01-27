using CustomControls;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Presentation;
using System;
using System.Diagnostics;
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
        private void UpdateAppSettings(AppSettings settings)
        {
            UpdateColors(settings);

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

            sbtnMode.SelectedColor = color(settings.MainColor);
            sbtnWordsModes.SelectedColor = color(settings.MainColor);
            sbtnTimeModes.SelectedColor = color(settings.MainColor);

            LoadWindowStateSettings(settings);

            LoadFormBorderStyleSettings(settings);

            rtbCapsLock.ForeColor = Color.Black;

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

        private void UpdateColors(AppSettings settings)
        {
            Color MainColor = color(settings.MainColor);
            Color BackColor = color(settings.FormBackColor);
            Color FontColor = color(settings.FontColor);
            Color CurrentWordColor = color(settings.CurrentWordColor);
            Color TypeBarColor = color(settings.TypeBarColor);
            Color CountersColor = color(settings.CountersColor);

            UpdateMainColor(MainColor);
            
            UpdateFontColor(this,FontColor);
            UpdateFontColor(pnlKeyboard,FontColor);

            UpdateFontColor(pnlSettings,FontColor);
            UpdateFontColor(flpnlProfile, CountersColor);

            ChangeSomeColorsAccordingToFormBackColor();

            ChangeCountersForeColor(CountersColor);
            this.BackColor = BackColor;
            tbType.ForeColor = TypeBarColor;
        }

        /// <summary>
        /// Update Control ForeColor and his children
        /// </summary>
        void UpdateFontColor(Control Control, Color NewColor)
        {
            foreach (Control c in Control.Controls)
            {
                c.ForeColor = NewColor;

                foreach (Control child in c.Controls)
                    UpdateFontColor(child, NewColor);
            }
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
            clrbtnMain.SelectedColor = color(Settings.MainColor);
            clrbtnKeyhighlight.SelectedColor = color(Settings.KeyHighlightColor);
        }

        private bool ImportSettingsFromClipBoard()
        {
            string jsonString = Clipboard.GetText();

            try
            {
                Settings = AppSettings.Deserialize(jsonString);

                AppSettings.SaveToFile(Settings);

                UpdateAppSettings(Settings);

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
