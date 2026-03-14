using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Typing_Test.Properties;
using Typing_Test.UI.Custom_Controls;
using static Typing_Test.AppSettingsHelper;


namespace Typing_Test
{
    public partial class TypingTest
    {

        #region Form
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadApplication();
        }

        private void PerformHotKey(Keys keyData)
        {
            if (InTestArea() && keyData == (Keys.Control | Keys.R)) // keyData can contain modifier state and key
                btnRepeat_Click(null, null);

            else if (keyData == (Keys.Control | Keys.W))
                this.Close();

            else if (keyData == (Keys.Control | Keys.F))
                ToggleFullScreen();

            else if (keyData == Keys.Escape)
                ToggleSettings();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
                /* Override to add hot keys */


            // Prevent repeating If user hold key.
            bool isRepeat = ((msg.LParam.ToInt32() >> 30) & 1) == 1;
            short WM_KEYDOWN = 0x100;

            if (isRepeat || msg.Msg != WM_KEYDOWN)
                return base.ProcessCmdKey(ref msg, keyData); 

            PerformHotKey(keyData);

            CheckCapsLock();

            bool quickRestart =
                (Settings.QuickRestart == enQuickRestart.Tab && keyData == Keys.Tab) ||
                (Settings.QuickRestart == enQuickRestart.Enter && keyData == Keys.Enter);

            if (InTestArea() && quickRestart)
                PerformBtnRestartClick();

            if (keyData == (Keys.Control | Keys.Tab))
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                rtbWords.ZoomFactor = 2f;

            else if (this.WindowState == FormWindowState.Normal)
                rtbWords.ZoomFactor = 1.45f;

            Settings.WindowState = this.WindowState;
        }

        private void Form1_BackColorChanged(object sender, EventArgs e)
        {
            ChangeSomeColorsAccordingToFormBackColor();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            AppSettingsHelper.SaveToFile(Settings);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Show();
            this.BringToFront();
            this.Activate();
        }
        #endregion

        #region TypeBar
        private void TypeBar_TextChanged(object sender, EventArgs e)
        {
            ToastNotification.ClearAll();

            if (Settings.KeyboardState == enKeyboardState.Next)
                HighLightNextCharacter();

            ProcessTyping();
        }

        private void TypeBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (Settings.KeyboardState == enKeyboardState.React && KeyboardDictionary.TryGetValue(e.KeyCode, out var label))
            {
                HighLightReactCharacter(label);
            }

            if (e.Control && e.KeyCode == Keys.Back)
            {
                PerformCtrlBackSpace(e);
            }
        }

        #endregion

        #region MainButtons

        private void btnTyping_Click(object sender, EventArgs e)
        {
            if (InTestArea())
                return;


            if (ForceRestart)
            {
                ForceRestart = false;
                SelectMode(Settings.Mode);
            }
            else
            {
                if (IsTestCompleted)
                    MoveTo(tabResult);
                else
                    MoveTo(tabTyping);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenSettings();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            if(TestRepository.TestsCompletedCount(null,null) == 0)
            {
                Notify("Play a game to show profile.", color(Settings.MainColor));
                return;
            }

            ShowProfile();
        }

        private void btnFullScreen_Click(object sender, EventArgs e)
        {
            ToggleFullScreen();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            PerformBtnRestartClick();
        }
        private void btnRepeat_Click(object sender, EventArgs e)
        {
            IsTestCompleted = false;
            MoveTo(tabTyping);
        }

        #endregion

        #region Configuration
        private void lbImportSettings_Click(object sender, EventArgs e)
        {
            if (ImportSettingsFromClipBoard())
            {
                ForceRestart = true;
                UpdateAppSettings(Settings);
                Notify("JSON settings loaded!", Color.Green);

            }
            else
                Notify("JSON settings is invalid!", Color.Red);
        }

        private void lbExportSettings_Click(object sender, EventArgs e)
        {
            ExportSettingsFromClipBoard();

            Notify("JSON settings copied!", Color.Green);
        }

        private void lbResetDefaultSettings_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset settings to default?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                Settings = AppSettings.DefaultValues();
                AppSettingsHelper.SaveToFile(Settings);
                ForceRestart = true;
                UpdateAppSettings(Settings);
                ResetTest(false);
                Notify("Defaults restored.", Color.Green);
            }
        }
        #endregion

        #region Profile
        private void lbClearResults_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear results?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                TestRepository.ClearTypingTestsResultsTable();
                dgvResults.DataSource = null;
                Notify("Results cleared.", color(Settings.MainColor));
            }
        }

        private void lbExportResultsToExcel_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0)
            {
                Notify("There are no results to export!", Color.Red);
                return;
            }

            sfdExportResultsToExcel.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfdExportResultsToExcel.FileName = "Typing_Results.xlsx";

            if (sfdExportResultsToExcel.ShowDialog() == DialogResult.OK)
            {
                Cursor = Cursors.WaitCursor;
                TestRepository.ExportTypingTestsToExcel(sfdExportResultsToExcel.FileName);
                Cursor = Cursors.Default;
                Notify("Results exported to Excel!", Color.Green);
            }
        }

        private void llbShowAllHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PerformShowHistoryButton();
        }

        private void btnBackToProfile_Click(object sender, EventArgs e)
        {
            ShowProfile();
        }

        #endregion

        #region LiveWPM
        private void tbLiveWPM_ForeColorChanged(object sender, EventArgs e)
        {
            ChangeCountersFontColor(tbLiveWPM.ForeColor);
        }

        private void tbLiveWPM_BackColorChanged(object sender, EventArgs e)
        {
            ChangeCountersBackColor(tbLiveWPM.BackColor);
        }
        #endregion

        #region SegmentedButtonsSettings

        private void sbtnMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sbtnMode.SelectedItem == "time")
                Settings.Mode = AppSettingsHelper.Mode(sbtnTimeModes.SelectedItem);
            else
                Settings.Mode = AppSettingsHelper.Mode(sbtnWordsModes.SelectedItem);

            SelectMode(Settings.Mode);
        }

        private void sbtnTimeModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            enMode Mode = AppSettingsHelper.Mode(sbtnTimeModes.SelectedItem);
            ChangeNumberOfSeconds(Mode);
        }

        private void sbtnWordsModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            enMode Mode = AppSettingsHelper.Mode(sbtnWordsModes.SelectedItem);
            ChangeNumberOfWords(Mode);
        }

        private void sbtnLiveWPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sbtnLiveWPM.SelectedItem == "On")
            {
                Settings.LiveWPM = true;
                tbLiveWPM.Show();
            }
            else
            {
                Settings.LiveWPM = false;
                tbLiveWPM.Hide();
            }
        }

        private void sbtnQuickRestart_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.QuickRestart = AppSettingsHelper.QuickRestart(sbtnQuickRestart.SelectedItem);
        }

        private void sbtnTypeBarVisible_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.TypeBarVisible = sbtnTypeBarVisible.SelectedItem == "On";
        }
        private void sbtnKeyboard_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.KeyboardState = AppSettingsHelper.KeyboardState(sbtnKeyboard.SelectedItem);

            pnlKeyboard.Visible = Settings.KeyboardState != enKeyboardState.Off;
        }

        #endregion

        #region MouseEnter
        private void rtbFinalWPM_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                Test.WPM.ToString("F2") + " WPM",
                rtbFinalWPM,0,-30
            );
        }

        private void pbBest_MouseEnter(object sender, EventArgs e)
        {
            toolTip.ForeColor = color(Settings.CountersColor);
            toolTip.BackColor = this.BackColor;
            toolTip.Show(
                "+" + Diff_WPM.ToString("F2"),
                pbBest,+40,0
            );
        }

        private void rtbDuration_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                Test.DurationSeconds.ToString("F2") + "s",
                rtbDuration,0,-30
            );
        }

        private void rtbAccuracy_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                Test.Accuracy.ToString("F2") + "%",
                rtbAccuracy,0,-30
            );
        }

        private void rtbCharacters_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                "correct\nincorrect",
                rtbCharacters,0,-70
            );
        }

        private void rtbWordsCounter_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                "correct\nincorrect",
                rtbWordsCounter,0,-70
            );
        }

        private void rtbRawWPM_MouseEnter(object sender, EventArgs e)
        {
            ShowToolTip(
                Test.RawWPM.ToString("F2") + " raw WPM",
                rtbRawWPM,0,-30
            );
        }

        private void lbProfilePlayingSince_MouseEnter(object sender, EventArgs e)
        {
            TestInfo FirstTest = TestRepository.GetTests(null, false, 1).FirstOrDefault();

            if (FirstTest is null) return;

            int DaysAgo = (DateTime.Now - FirstTest.TestDate).Days;

            if (DaysAgo > 0)
                ShowToolTip($"{DaysAgo} days ago", lbProfilePlayingSince,lbProfilePlayingSince.Right, -5);
        }

        private void lbProfileTestsCompleted_MouseEnter(object sender, EventArgs e)
        {
            TestInfo LastTest = TestRepository.GetTests(null,true,1).FirstOrDefault();

            if(LastTest != null)
                ShowToolTip(
                    $"Last test at:\n{LastTest.TestDate.ToString("g")}",
                    lbProfileTestsCompleted,-35,-70
                );
        }
        private void lbProfileTestsStarted_MouseEnter(object sender, EventArgs e)
        {
            double Completed = double.Parse(lbProfileTestsCompleted.Text);
            double Started = double.Parse(lbProfileTestsStarted.Text);

            if (Started < 1) return;

            double CompletePercentage = Completed / Started * 100;
            ShowToolTip(CompletePercentage.ToString("F0")+"% Completed",
                lbProfileTestsStarted, -20, -45
            );
        }

        private void lbProfileTotalWords_MouseEnter(object sender, EventArgs e)
        {
            int CorrectWords = TestRepository.CorrectWordsTyped();
            int WrongWords = TestRepository.WrongWordsTyped();
            double CorrectPercentage = (double)CorrectWords / (CorrectWords + WrongWords) * 100;
            double WrongPercentage = 100 - CorrectPercentage;

            if (double.IsNaN(CorrectPercentage))
            {
                CorrectPercentage = WrongPercentage = 0;
            }

            string Text = $"{CorrectWords} correct ({CorrectPercentage.ToString("f1")}%)\n"
                 + $"{WrongWords} wrong ({WrongPercentage.ToString("f1")}%)";

            ShowToolTip(Text, lbProfileTotalWords, -10, -80);
        }

        private void lbProfileTotalCharacters_MouseEnter(object sender, EventArgs e)
        {
            int CorrectCharacters = TestRepository.CorrectCharactersTyped();
            int WrongCharacters = TestRepository.WrongCharactersTyped();
            double CorrectPercentage = (double)CorrectCharacters / (CorrectCharacters + WrongCharacters) * 100;
            double WrongPercentage = 100 - CorrectPercentage;

            if (double.IsNaN(CorrectPercentage))
            {
                CorrectPercentage = WrongPercentage = 0;
            }

            string Text = $"{CorrectCharacters} correct ({CorrectPercentage.ToString("f1")}%)\n"
                 + $"{WrongCharacters} wrong ({WrongPercentage.ToString("f1")}%)";

            ShowToolTip(Text, lbProfileTotalCharacters, -10, -80);
        }

        private void btnRepeat_MouseEnter(object sender, EventArgs e)
        {
            toolTip.ForeColor = color(Settings.MainColor);
            toolTip.Show("Repeat",btnRepeat,-8,-40);
        }

        private void btnRestart_MouseEnter(object sender, EventArgs e)
        {
            toolTip.ForeColor = color(Settings.MainColor);
            toolTip.Show("Restart", btnRestart, -10, -40);
        }

        private void Controls_MouseLeave(object sender, EventArgs e)
        {
            toolTip.Hide((Control)sender);
        }

        private void lbProfileTimeTyping_MouseEnter(object sender, EventArgs e)
        {
            lbProfileTimeTyping.Text = "hh:mm:ss";
        }

        private void lbProfileTimeTyping_MouseLeave(object sender, EventArgs e)
        {
            lbProfileTimeTyping.Text = TestRepository.TotalTimeTyping().ToString(@"hh\:mm\:ss");
        }

        private void lbProfileCurrentStreak_MouseEnter(object sender, EventArgs e)
        {
            bool ClaimedToday = TestRepository.ClaimedTodayStreak();

            string tip = $"Claimed today: {(ClaimedToday ? "yes" : "no")}";

            if (ClaimedToday)
            {
                TimeSpan ComeBackIn = DateTime.Today.AddDays(1) - DateTime.Now;
                byte ComeBackInHours = (byte)Math.Round(ComeBackIn.TotalHours);

                tip += $"\nCome back in: {ComeBackInHours} hour{(ComeBackInHours == 1 ?"":"s")}";
            }

            ShowToolTip(
                tip,
                lbProfileCurrentStreak,
                lbProfileCurrentStreak.Size.Width,0
            );
        }

        #endregion

        #region ChangingColors
        void ChangePictureColors(Color NewColor)
        {
            btnProfile.Image?.Dispose();
            btnSettings.Image?.Dispose();
            btnFullScreen.Image?.Dispose();
            btnTyping.Image?.Dispose();
            btnRestart.BackgroundImage?.Dispose();
            btnRepeat.BackgroundImage?.Dispose();

            btnProfile.Image = ImageHelper.TintImage(Resources.Profile, NewColor);
            btnSettings.Image = ImageHelper.TintImage(Resources.setting, NewColor);
            btnFullScreen.Image = ImageHelper.TintImage(Resources.fullscreen, NewColor);
            btnTyping.Image = ImageHelper.TintImage(Resources.keyboard, NewColor);
            btnRestart.BackgroundImage = ImageHelper.TintImage(Resources.Restart4, NewColor);
            btnRepeat.BackgroundImage = ImageHelper.TintImage(Resources.Repeat2, NewColor);
        }

        void UpdateMainColor(Color NewColor)
        {
            Settings.MainColor = color(NewColor);

            ChangePictureColors(NewColor);

            rtbCapsLock.BackColor = NewColor;

            tbType.FocusColor = NewColor;
            btnRestart.FlatAppearance.BorderColor = NewColor;
            btnRepeat.FlatAppearance.BorderColor = NewColor;

            sbtnLiveWPM.SelectedColor = NewColor;
            sbtnKeyboard.SelectedColor = NewColor;
            sbtnQuickRestart.SelectedColor = NewColor;
            sbtnTypeBarVisible.SelectedColor = NewColor;

            UpdateSelectionColorButtons();
        }

        private void lbChangeMainColor_Click(object sender, EventArgs e)
        {
            Settings.MainColor = color(clrbtnMain.SelectedColor);

            UpdateAppColors(Settings);
        }

        private void lbChangeFormBackColor_Click(object sender, EventArgs e)
        {
            Settings.BackColor = color(clrbtnBack.SelectedColor);
            this.BackColor = clrbtnBack.SelectedColor;

            UpdateAppColors(Settings);
        }

        private void lbChangeForeColor_Click(object sender, EventArgs e)
        {
            Settings.FontColor = color(clrbtnFont.SelectedColor);

            UpdateAppColors(Settings);
        }

        private void lbChangeCurrentWordColor_Click(object sender, EventArgs e)
        {
            Settings.CurrentWordColor = color(clrbtnCurrentWord.SelectedColor);

            UpdateAppColors(Settings);
        }

        private void lbChangeCorrectWordColor_Click(object sender, EventArgs e)
        {
            Settings.CorrectWordColor = color(clrbtnCorrectWord.SelectedColor);
        }

        private void lbChangeWrongWordColor_Click(object sender, EventArgs e)
        {
            Settings.WrongWordColor = color(clrbtnWrongWord.SelectedColor);
        }

        private void lbChangetbTypeForeColor_Click(object sender, EventArgs e)
        {
            tbType.ForeColor = clrbtnTypeBarFont.SelectedColor;
            Settings.TypeBarColor = color(tbType.ForeColor);
        }

        private void lbChangeCountersColor_Click(object sender, EventArgs e)
        {
            tbLiveWPM.ForeColor = clrbtnCounters.SelectedColor;
            Settings.CountersColor = color(tbLiveWPM.ForeColor);
        }

        private void clrbtnKeyhighlight_Click(object sender, EventArgs e)
        {
            Settings.KeyHighlightColor = color(clrbtnKeyhighlight.SelectedColor);
        }
        #endregion

        private void tUpdateUI_Tick(object sender, EventArgs e)
        {
            UpdateTestTimer();
        }

        private void cbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            ForceRestart = true;
            Settings.Language = cbLanguage.SelectedItem.ToString();
            ChangeLanguage(Settings.Language);
        }

        void EnterTypingArea()
        {
            tbType.Show();

            ShowModsButtons();

            if (Settings.QuickRestart == enQuickRestart.Off)
                btnRestart.Show();
            else
                btnRestart.Hide();

            if (Settings.TypeBarVisible)
                ShowTypeBar();
            else
                HideTypeBar();


            tbType.Focus();
        }

        void ExitTypingArea()
        {
            btnRestart.Hide();
            tbType.Hide();

            HideModsButtons();
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (InTestArea())
                EnterTypingArea();
            else
                ExitTypingArea();
        }

        private void tkbKeyboardHighlightMilliseconds_Scroll(object sender, EventArgs e)
        {
            Settings.KeyHighlightDuration = tkbKeyHighlightDuration.Value;
            lbKeyHighlightDurationValue.Text = $"{Settings.KeyHighlightDuration} ms";
        }

        private void llbDevelopedBy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://github.com/mos2afa");
        }
    }
}
