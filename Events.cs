using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Typing_Test.AppSettings;

namespace Typing_Test
{
    public partial class TypingTest
    {

        #region Form
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFirstTime();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            PerformKeyDown(e);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                rtbWords.ZoomFactor = 2f;
            }

            if (this.WindowState == FormWindowState.Normal)
            {
                rtbWords.ZoomFactor = 1.45f;
            }
        }

        private void Form1_BackColorChanged(object sender, EventArgs e)
        {
            ChangeSomeColorsAccordingToFormBackColor();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            UpdateSettingsObject(Settings);
            AppSettings.SaveToFile(Settings);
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
            tbTypeTextChanged();
        }

        private void TypeBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (Settings.KeyboardState == KeyboardState.React && KeyboardDictionary.TryGetValue(e.KeyCode, out var label))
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
            if (tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult)
                return;


            if (IsTestCompleted)
                tabs.SelectTab(tabResult);
            else
                tabs.SelectTab(tabTyping);

            ResetTest();

            tbType.Focus();

            CanType();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenSettingsIfNotOpened();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ResetTest();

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

        #endregion

        #region Configuration
        private void lbImportSettings_Click(object sender, EventArgs e)
        {
            if (ImportSettingsFromClipBoard())
            {
                UpdateColorButtons();
                MessageBox.Show("Settings Loaded Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error while Importing Settings.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lbExportSettings_Click(object sender, EventArgs e)
        {
            ExportSettingsFromClipBoard();

            MessageBox.Show("Settings Copied To Clipboard Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lbResetDefaultSettings_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset settings to default?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Settings = AppSettings.DefaultValues();
                AppSettings.SaveToFile(Settings);
                LoadSettings(Settings);
                UpdateColorButtons();
                SetFirstWordColor();
                MessageBox.Show("Settings have been reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Results Are Clear Now.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lbExportResultsToExcel_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0)
            {
                MessageBox.Show("There are no results to export!");
                return;
            }

            sfdExportResultsToExcel.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfdExportResultsToExcel.FileName = "Typing_Results.xlsx";

            if (sfdExportResultsToExcel.ShowDialog() == DialogResult.OK)
            {
                Cursor = Cursors.WaitCursor;
                TestRepository.ExportTypingTestsToExcel(sfdExportResultsToExcel.FileName);
                Cursor = Cursors.Default;
                MessageBox.Show("Results exported to Excel successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lbShowResults_Click(object sender, EventArgs e)
        {
            PerformShowResultsButton();
        }

        private void lbHideResults_Click(object sender, EventArgs e)
        {
            tabs.SelectTab(tabSettings);

            dgvResults.DataSource = null;
        }

        private void btnBackToProfile_Click(object sender, EventArgs e)
        {
            tabs.SelectTab(tabProfile);
        }

        #endregion

        #region LiveWPM
        private void tbLiveWPM_ForeColorChanged(object sender, EventArgs e)
        {
            ChangeCountersForeColor(tbLiveWPM.ForeColor);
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
                PerformBtnTimeClick();
            else
                PerformBtnWordsClick();
        }

        private void sbtnTimeModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeNumberOfSeconds(short.Parse(sbtnTimeModes.SelectedItem));
        }

        private void sbtnWordsModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeNumberOfWords(short.Parse(sbtnWordsModes.SelectedItem));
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
            Settings.QuickRestart = (QuickRestart)Enum.Parse(typeof(QuickRestart), sbtnQuickRestart.SelectedItem);
        }

        private void sbtnTypeBarVisible_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.TypeBarVisible = sbtnTypeBarVisible.SelectedItem == "On";
        }
        private void sbtnKeyboard_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.KeyboardState = (KeyboardState)Enum.Parse(typeof(KeyboardState), sbtnKeyboard.SelectedItem);

            pnlKeyboard.Visible = Settings.KeyboardState != KeyboardState.Off;
        }

        #endregion

        #region MouseEnterCounters
        private void rtbFinalWPM_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                TestInfo.WPM.ToString("F2") + " WPM",
                rtbFinalWPM,
                0,
                -30
            );
        }

        private void pbBest_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                "+" + Diff_WPM.ToString("F2"),
                pbBest,
                +40,
                0
            );
        }

        private void rtbDuration_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                TestInfo.DurationSeconds.ToString("F2") + "s",
                rtbDuration,
                0,
                -30
            );
        }

        private void rtbAccuracy_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                TestInfo.Accuracy.ToString("F2") + "%",
                rtbAccuracy,
                0,
                -30
            );
        }

        private void rtbCharacters_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                "correct\nincorrect",
                rtbCharacters,
                0,
                -70
            );
        }

        private void rtbWordsCounter_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                "correct\nincorrect",
                rtbWordsCounter,
                0,
                -70
            );
        }

        private void rtbRawWPM_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show(
                TestInfo.RawWPM.ToString("F2") + " raw WPM",
                rtbRawWPM,
                0,
                -30
            );
        }

        private void Counters_MouseLeave(object sender, EventArgs e)
        {
            toolTip.Hide((Control)sender);
        }
        #endregion

        #region ChangingColors
        private void lbChangeFormBackColor_Click(object sender, EventArgs e)
        {
            Settings.FormBackColor = color(clrbtnBack.SelectedColor);
            this.BackColor = clrbtnBack.SelectedColor;
        }

        private void lbChangertbWordsForeColor_Click(object sender, EventArgs e)
        {
            rtbWords.ForeColor = clrbtnFont.SelectedColor;
            Settings.FontColor = color(rtbWords.ForeColor);

            SetFirstWordColor();
        }

        private void lbChangeCurrentWordColor_Click(object sender, EventArgs e)
        {
            Settings.CurrentWordColor = color(clrbtnCurrentWord.SelectedColor);

            SetFirstWordColor();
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

        private void lbChangeSelectColor_Click(object sender, EventArgs e)
        {
            Settings.SelectColor = color(clrbtnSelect.SelectedColor);

            UpdateSelectionColorButtons();
        }
        #endregion

        private void tUpdateUI_Tick(object sender, EventArgs e)
        {
            UpdateTestTimer();
        }

        private void cbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            TestInfo.Language = cbLanguage.SelectedItem.ToString();
            ChangeCurrentLanguage(TestInfo.Language);
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult)
            {
                tbType.Show();

                ShowModsButtons();

                if (Settings.QuickRestart == QuickRestart.Off)
                    btnRestart.Show();
                else
                    btnRestart.Hide();

                if (Settings.TypeBarVisible)
                    ShowTypeBar();
                else
                    HideTypeBar();
            }
            else
            {
                btnRestart.Hide();
                tbType.Hide();

                HideModsButtons();
            }
        }
    }
}
