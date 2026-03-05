using CustomControls;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Typing_Test.AppSettingsHelper;
using Control = System.Windows.Forms.Control;

namespace Typing_Test
{
    public partial class TypingTest
    {
        private void UpdateAppSettings(AppSettings settings)
        {
            UpdateAppColors(settings);

            UpdateColorButtons();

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

            tkbKeyHighlightDuration.Value = settings.KeyHighlightDuration;
            lbKeyHighlightDurationValue.Text = $"{tkbKeyHighlightDuration.Value} ms";

            LoadWindowStateSettings(settings);

            LoadFormBorderStyleSettings(settings);

            rtbCapsLock.ForeColor = Color.Black;

            cbLanguage.SelectedItem = settings.Language;
        }

        private void UpdateAppColors(AppSettings settings)
        {
            Color MainColor = color(settings.MainColor);
            Color BackColor = color(settings.BackColor);
            Color FontColor = color(settings.FontColor);
            Color CurrentWordColor = color(settings.CurrentWordColor);
            Color TypeBarColor = color(settings.TypeBarColor);
            Color CountersColor = color(settings.CountersColor);

            UpdateMainColor(MainColor);
            
            SetControlTreeFontColor(this,FontColor);
            SetControlTreeFontColor(pnlSettings, MainColor);
            SetControlTreeFontColor(pnlKeyboard, FontColor);

            ChangeCountersFontColor(CountersColor);

            this.BackColor = BackColor;
            ChangeSomeColorsAccordingToFormBackColor();

            SetFontColorForType<SegmentedButton>(this,color(settings.FontColor));
            SetFontColorForType<Label>(gbHotKeys, MainColor);

            tbType.ForeColor = TypeBarColor;
        }

        /// <summary>
        /// Update Control ForeColor and his children
        /// </summary>
        void SetControlTreeFontColor(Control Control, Color NewColor)
        {
            foreach (Control c in Control.Controls)
            {
                c.ForeColor = NewColor;

                foreach (Control child in c.Controls)
                    SetControlTreeFontColor(child, NewColor);
            }
        }

        private void SetFontColorForType<T>(Control parent, Color color) where T : Control
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is T)
                    ctrl.ForeColor = color;

                if (ctrl.HasChildren)
                    SetFontColorForType<T>(ctrl, color);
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

        private void ChangeLanguage(string NewLanguage)
        {
            Settings.Language = NewLanguage;
            Test.Language = NewLanguage;

            string AllWords = LanguageRepository.GetLanguageWords(NewLanguage);
            AllLanguageWords = AllWords.Split(' ').ToList();
            RestartWords();
        }

        private void OpenSettings()
        {
            if (!(tabs.SelectedTab == tabSettings))
                MoveTo(tabSettings);
        }

        private void UpdateColorButtons()
        {
            clrbtnBack.SelectedColor = color(Settings.BackColor);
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
                Settings = AppSettingsHelper.Deserialize(jsonString);

                AppSettingsHelper.SaveToFile(Settings);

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
            string jsonString = AppSettingsHelper.Serialize(Settings);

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
