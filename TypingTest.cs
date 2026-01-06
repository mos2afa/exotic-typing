using DocumentFormat.OpenXml.Office.SpreadSheetML.Y2023.MsForms;
using DocumentFormat.OpenXml.Packaging;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Windows.Forms;

namespace Typing_Test
{
    public partial class TypingTest : Form
    {
        public TypingTest()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFirstTime();
        }

        private void Form1_KeyDown_1(object sender, KeyEventArgs e)
        {
            PerformKeyDown(e);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            PerformBtnRestartClick();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            tbTypeTextChanged();
        }

        private void tbType_KeyDown(object sender, KeyEventArgs e)
        {
            if (settings.Keyboard == Keyboard.React && KeyboardDictionary.TryGetValue(e.KeyCode, out var label))
            {
                HighLightReactCharacter(label);
            }

            if (e.Control && e.KeyCode == Keys.Back)
            {
                PerformCtrlBackSpace(e);
            }
        }

        private void Form1_BackColorChanged(object sender, EventArgs e)
        {
            ChangeSomeColorsAccordingToFormBackColor();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenSettingsIfNotOpened();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ToggleFullScreen();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            UpdateSettingsObject(settings);
            AppSettings.SaveToFile(settings);
        }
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
            if(MessageBox.Show("Are you sure you want to reset settings to default?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                settings = AppSettings.DefaultValues();
                AppSettings.SaveToFile(settings);
                LoadSettings(settings);
                UpdateColorButtons();
                SetFirstWordColor();
                MessageBox.Show("Settings have been reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tUpdateUI_Tick(object sender, EventArgs e)
        {
            UpdateTestTimer();
        }

        private void cbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            Test.Language = cbLanguage.SelectedItem.ToString();
            ChangeCurrentLanguage(Test.Language);
        }

        private void lbClearResults_Click_1(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to clear results?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Test.ClearTypingTestsResultsTable();
                dgvResults.DataSource = null;
                MessageBox.Show("Results Are Clear Now.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lbExportResultsToExcel_Click(object sender, EventArgs e)
        {
            if(dgvResults.Rows.Count == 0)
            {
                MessageBox.Show("There are no results to export!");
                return;
            }

            sfdExportResultsToExcel.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfdExportResultsToExcel.FileName = "Typing_Results.xlsx";

            if (sfdExportResultsToExcel.ShowDialog() == DialogResult.OK)
            {
                Cursor = Cursors.WaitCursor;
                Test.ExportTypingTestsToExcel(sfdExportResultsToExcel.FileName);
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

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult)
            {
                tbType.Show();
                
                ShowModsButtons();

                if (settings.QuickRestart == QuickRestart.Off)
                    btnRestart.Show();
                else
                    btnRestart.Hide();

                if (settings.TypeBarVisible)
                    tbType.Location = new Point(btnRestart.Location.X - tbType.Size.Width-5, btnRestart.Location.Y);
                else
                    tbType.Location = new Point(-1000, -1000);
            }
            else
            {
                btnRestart.Hide();
                tbType.Hide();

                HideModsButtons();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Show();
            this.BringToFront();
            this.Activate();
        }

        private void tbLiveWPM_ForeColorChanged(object sender, EventArgs e)
        {
            ChangeCountersForeColor(tbLiveWPM.ForeColor);
        }

        private void tbLiveWPM_BackColorChanged(object sender, EventArgs e)
        {
            ChangeCountersBackColor(tbLiveWPM.BackColor);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ResetTest();

            tabs.SelectedTab = tabProfile;



            (double Words10WPM,double Words10Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Words10);

            lbProfileWords10WPM.Text = Words10WPM.ToString("F0");
            lbProfileWords10Acc.Text = Words10Accuracy.ToString("F0") + "%";

            (double Words25WPM, double Words25Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Words25);

            lbProfileWords25WPM.Text = Words25WPM.ToString("F0");
            lbProfileWords25Acc.Text = Words25Accuracy.ToString("F0") + "%";

            (double Words50WPM, double Words50Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Words50);

            lbProfileWords50WPM.Text = Words50WPM.ToString("F0");
            lbProfileWords50Acc.Text = Words50Accuracy.ToString("F0") + "%";

            (double Words100WPM, double Words100Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Words100);

            lbProfileWords100WPM.Text = Words100WPM.ToString("F0");
            lbProfileWords100Acc.Text = Words100Accuracy.ToString("F0") + "%";



            (double Time15WPM, double Time15Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Time15);

            lbProfileTime15WPM.Text = Time15WPM.ToString("F0");
            lbProfileTime15Acc.Text = Time15Accuracy.ToString("F0") + "%";

            (double Time30WPM, double Time30Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Time30);

            lbProfileTime30WPM.Text = Time30WPM.ToString("F0");
            lbProfileTime30Acc.Text = Time30Accuracy.ToString("F0") + "%";

            (double Time60WPM, double Time60Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Time60);

            lbProfileTime60WPM.Text = Time60WPM.ToString("F0");
            lbProfileTime60Acc.Text = Time60Accuracy.ToString("F0") + "%";

            (double Time120WPM, double Time120Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Time120);

            lbProfileTime120WPM.Text = Time15WPM.ToString("F0");
            lbProfileTime120Acc.Text = Time15Accuracy.ToString("F0") + "%";
        }

        private void btnBackToProfile_Click(object sender, EventArgs e)
        {
            tabs.SelectTab(tabProfile);
        }

        private void sbtnKeyboard_SelectedIndexChanged(object sender, EventArgs e)
        {
            settings.Keyboard = (Keyboard)Enum.Parse(typeof(Keyboard),sbtnKeyboard.SelectedItem);

            pnlKeyboard.Visible = settings.Keyboard != Keyboard.Off;
        }

        private void btnTyping_Click(object sender, EventArgs e)
        {
            if(tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult)
                return;


            if (IsTestCompleted)
                tabs.SelectTab(tabResult);
            else
                tabs.SelectTab(tabTyping);

            ResetTest();

            tbType.Focus();

            CanType();
        }
        private void sbtnLiveWPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sbtnLiveWPM.SelectedItem == "On")
            {
                settings.LiveWPM = true;
                tbLiveWPM.Show();
            }
            else
            {
                settings.LiveWPM = false;
                tbLiveWPM.Hide();
            }
        }

        private void sbtnQuickRestart_SelectedIndexChanged(object sender, EventArgs e)
        {
            settings.QuickRestart = (QuickRestart)Enum.Parse(typeof(QuickRestart),sbtnQuickRestart.SelectedItem);
        }

        private void sbtnTimeModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeNumberOfSeconds(short.Parse(sbtnTimeModes.SelectedItem));
        }

        private void sbtnWordsModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeNumberOfWords(short.Parse(sbtnWordsModes.SelectedItem));
        }

        private void sbtnMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sbtnMode.SelectedItem == "time")
                PerformBtnTimeClick();
            else
                PerformBtnWordsClick();
        }

        private void sbtnTypeBarVisible_SelectedIndexChanged(object sender, EventArgs e)
        {
            settings.TypeBarVisible = sbtnTypeBarVisible.SelectedItem == "On";
        }
    }
}
