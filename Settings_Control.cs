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
        System.Windows.Forms.Button CurrentBtn;

        public AppSettings settings;

        private void LoadFirstTime()
        {
            CurrentBtn = btn15;

            if (!File.Exists(Global.LocalAppDataDbPath))
            {
                File.Copy(Global.Clean_DB_Path, Global.LocalAppDataDbPath);
            }

            Languages.GetAllLanguageNames().ForEach(L => cbLanguage.Items.Add(L));

            if (!File.Exists(Global.JsonSettingsPath))
            {
                settings = AppSettings.DefaultValues();
                using (File.Create(Global.JsonSettingsPath)) { };
                AppSettings.SaveToFile(settings);
            }

            settings = AppSettings.LoadFromFile();

            LoadSettings(settings);

            tbType.Select();

            RestartWords();

            tabs.SelectTab(tabTyping);

            ChangeSomeColorsAccordingToFormBackColor();

            btn15.BackColor = color(settings.SelectColor);
            btnTime.BackColor = color(settings.SelectColor);

            CustomizeToolTip();

            InitializeKeyboardDictionary();

            CheckCapsLock();

            UpdateColorButtons();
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

            btnTime.BackColor = color(settings.SelectColor);
            btnWords.BackColor = Color.Black;

            tbTimer.Show();
            tbWordsCounter.Hide();

            NumberOfWords = 1000;
            CurrentWords = new string[NumberOfWords];

            ResetTest();

            BringToFrontTimeButtons();

            CurrentBtn = btn15;
            ChangeNumberOfSeconds(CurrentBtn);
        }

        private void PerformBtnWordsClick()
        {
            if (Test.IsWordsMode()) return;

            Test.Mode = enMode.Words10;

            btnWords.BackColor = color(settings.SelectColor);
            btnTime.BackColor = Color.Black;

            tbTimer.Hide();
            tbWordsCounter.Show();

            NumberOfSeconds = short.MaxValue;

            ResetTest();

            BringToFrontWordButtons();

            CurrentBtn = btn10;
            ChangeNumberOfWords(CurrentBtn);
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

        private void lbChangeFormBackColor_Click(object sender, EventArgs e)
        {
            settings.FormBackColor = color(clrbtnBack.SelectedColor);
            this.BackColor = clrbtnBack.SelectedColor ;
        }

        private void lbChangertbWordsForeColor_Click(object sender, EventArgs e)
        {
            rtbWords.ForeColor = clrbtnFont.SelectedColor;
            settings.FontColor = color(rtbWords.ForeColor);

            SetFirstWordColor();
        }

        private void lbChangeCurrentWordColor_Click(object sender, EventArgs e)
        {
            settings.CurrentWordColor = color(clrbtnCurrentWord.SelectedColor);

            SetFirstWordColor();
        }

        private void lbChangeCorrectWordColor_Click(object sender, EventArgs e)
        {
            settings.CorrectWordColor = color(clrbtnCorrectWord.SelectedColor);
        }

        private void lbChangeWrongWordColor_Click(object sender, EventArgs e)
        {
            settings.WrongWordColor = color(clrbtnWrongWord.SelectedColor);
        }

        private void lbChangetbTypeForeColor_Click(object sender, EventArgs e)
        {
            tbType.ForeColor = clrbtnTypeBarFont.SelectedColor;
            settings.TypeBarColor = color(tbType.ForeColor);
        }

        private void lbChangeCountersColor_Click(object sender, EventArgs e)
        {
            tbLiveWPM.ForeColor = clrbtnCounters.SelectedColor;
            settings.CountersColor = color(tbLiveWPM.ForeColor);
        }
        private void UpdateSelectionColorButtons()
        {
            if (Test.IsTimeMode())
                btnTime.BackColor = color(settings.SelectColor);
            else
                btnWords.BackColor = color(settings.SelectColor);

            CurrentBtn.BackColor = color(settings.SelectColor);
        }

        private void clrbtnKeyhighlight_Click(object sender, EventArgs e)
        {
            settings.KeyHighlightColor = color(clrbtnKeyhighlight.SelectedColor);
        }

        private void lbChangeSelectColor_Click(object sender, EventArgs e)
        {
            settings.SelectColor = color(clrbtnSelect.SelectedColor);

            UpdateSelectionColorButtons();
        }

        // Override to process key commands for quick restart functionality
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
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
    }
}
