using System.Drawing;
using System.Windows.Forms;
using Size = System.Drawing.Size;
using Point = System.Drawing.Point;
using System.Linq;
using static Typing_Test.AppSettings;

namespace Typing_Test
{
    public partial class TypingTest
    {
        public void ChangeCountersForeColor(Color TargetColor)
        {
            tbTimer.ForeColor = TargetColor;
            tbLiveWPM.ForeColor = TargetColor;
            tbWordsCounter.ForeColor = TargetColor;

            toolTip.ForeColor = TargetColor;

            tabResult.Controls.OfType<RichTextBox>().ToList().ForEach(lbl => lbl.ForeColor = TargetColor);

            pbBest.BackColor = TargetColor;
        }

        public void ChangeCountersBackColor(Color TargetColor)
        {
            tbTimer.BackColor = TargetColor;
            tbLiveWPM.BackColor = TargetColor;
            tbWordsCounter.BackColor = TargetColor;

            toolTip.BackColor = TargetColor;

            tabResult.Controls.OfType<RichTextBox>().ToList().ForEach(lbl => lbl.BackColor = TargetColor);
        }

        private void ChangeSomeColorsAccordingToFormBackColor()
        {
            tbLiveWPM.BackColor = this.BackColor;

            pnlKeyboard.Controls.OfType<Label>().ToList().ForEach(lbl => lbl.BackColor = this.BackColor);
            tabs.TabPages.OfType<TabPage>().ToList().ForEach(p => p.BackColor = this.BackColor);

            flpnlSettings.BackColor = this.BackColor;
            flpnlProfile.BackColor = this.BackColor;
            pnlColors.BackColor = this.BackColor;
            pnlLanguage.BackColor = this.BackColor;
            panel1.BackColor = this.BackColor;
            panel2.BackColor = this.BackColor;
            panel3.BackColor = this.BackColor;
            panel4.BackColor = this.BackColor;
            pnlConfig.BackColor = this.BackColor;
            pnlKeyboard.BackColor = this.BackColor;
            rtbWords.BackColor = this.BackColor;
            tbType.BackColor = this.BackColor;
            cbLanguage.BackColor = this.BackColor;
            btnRestart.BackColor = this.BackColor;
        }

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
        }

        private void UpdateSelectionColorButtons()
        {
            if (Test.IsTimeMode())
            {
                sbtnMode.SelectedColor = color(settings.SelectColor);
                sbtnTimeModes.SelectedColor = color(settings.SelectColor);
            }
            else
            {
                sbtnMode.SelectedColor = color(settings.SelectColor);
                sbtnWordsModes.SelectedColor = color(settings.SelectColor);
            }
        }

        private void PerformShowResultsButton()
        {
            dgvResults.DataSource = Test.GetTypingTestsForShowing();

            dgvResults.GridColor = BackColor;
            dgvResults.ForeColor = color(settings.SelectColor);
            dgvResults.BackgroundColor = BackColor;
            dgvResults.DefaultCellStyle.BackColor = BackColor;

            dgvResults.EnableHeadersVisualStyles = false;

            dgvResults.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvResults.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = BackColor;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = color(settings.CurrentWordColor);

            dgvResults.RowHeadersDefaultCellStyle.BackColor = BackColor;
            dgvResults.RowHeadersDefaultCellStyle.ForeColor = color(settings.SelectColor);

            dgvResults.RowHeadersVisible = false;

            dgvResults.RowsDefaultCellStyle.BackColor = BackColor;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(1,3,70);

            dgvResults.Font = new Font(this.Font.FontFamily, 16.5f);

            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvResults.RowTemplate.Height = 50;

            tabs.SelectTab(tabResultsTable);
            dgvResults.ClearSelection();
        }

        private void ShowProfile()
        {
            tabs.SelectedTab = tabProfile;

            lbProfileTestsCompleted.Text = Test.TestsCount("English").ToString();

            lbProfileAverageWPM.Text = Test.GetAverageWPM("English").ToString("F0");
            lbProfileAverageWPMLast10Tests.Text = Test.GetAverageWPM("English", 10).ToString("F0");


            lbProfileAverageAccuracy.Text = Test.GetAverageAccuracy("English").ToString("F0")+"%";
            lbProfileAverageAccuracyLast10Tests.Text = Test.GetAverageAccuracy("English",10).ToString("F0")+"%";



            (double Words10WPM, double Words10Accuracy) = Test.GetMaxWPMAndHisAccuracy("English", enMode.Words10);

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

        public void HighLightNextCharacter()
        {
            if (NextKey != Keys.None && KeyboardDictionary.ContainsKey(NextKey))
            {
                KeyboardDictionary[NextKey].BackColor = color(settings.KeyHighlightColor);
            }

            if (KeyboardDictionary.TryGetValue(CurrentKey, out Label l) && NextKey != CurrentKey)
            {
                l.BackColor = this.BackColor;
            }

            CurrentKey = NextKey;
        }

        public void HighLightReactCharacter(Label lbl)
        {
            lbl.BackColor = color(settings.KeyHighlightColor);
            
            Timer t = new Timer();
            t.Interval = 100;
            t.Tick += (s, args) =>
            {
                lbl.BackColor = this.BackColor;
            
                t.Stop();
                t.Dispose();
            };
            
            t.Start();
        }

        private void PerformMouseDown(object sender, MouseEventArgs e)
        {
            e = null;
            this.ActiveControl = tbType;
        }

        private void CustomizeToolTip()
        {
            toolTip.BackColor = this.BackColor;
            toolTip.ForeColor = color( settings.CountersColor );

            // Enable custom drawing
            toolTip.OwnerDraw = true;

            toolTip.Draw += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", 16, FontStyle.Bold)) // larger font
                {
                    m.Graphics.FillRectangle(new SolidBrush(toolTip.BackColor), m.Bounds);
                    m.Graphics.DrawString(m.ToolTipText, f, new SolidBrush(toolTip.ForeColor), m.Bounds);
                }
            };

            toolTip.Popup += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", 16, FontStyle.Bold))
                {
                    Size size = TextRenderer.MeasureText(toolTip.GetToolTip(m.AssociatedControl), f);
                    m.ToolTipSize = new Size(size.Width + 10, size.Height + 10);
                }
            };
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
    }
}
