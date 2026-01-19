using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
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
            if (TestInfo.IsTimeMode())
            {
                sbtnMode.SelectedColor = color(Settings.SelectColor);
                sbtnTimeModes.SelectedColor = color(Settings.SelectColor);
            }
            else
            {
                sbtnMode.SelectedColor = color(Settings.SelectColor);
                sbtnWordsModes.SelectedColor = color(Settings.SelectColor);
            }
        }

        private void PerformShowResultsButton()
        {
            dgvResults.DataSource = TestRepository.GetTypingTestsForShowing();

            dgvResults.GridColor = BackColor;
            dgvResults.ForeColor = color(Settings.SelectColor);
            dgvResults.BackgroundColor = BackColor;
            dgvResults.DefaultCellStyle.BackColor = BackColor;

            dgvResults.EnableHeadersVisualStyles = false;

            dgvResults.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvResults.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = BackColor;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = color(Settings.CurrentWordColor);

            dgvResults.RowHeadersDefaultCellStyle.BackColor = BackColor;
            dgvResults.RowHeadersDefaultCellStyle.ForeColor = color(Settings.SelectColor);

            dgvResults.RowHeadersVisible = false;

            dgvResults.RowsDefaultCellStyle.BackColor = BackColor;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(1,3,70);

            dgvResults.Font = new Font(this.Font.FontFamily, 16.5f);

            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvResults.RowTemplate.Height = 50;

            tabs.SelectTab(tabResultsTable);
            dgvResults.ClearSelection();
        }

        private void PerformBtnTimeClick()
        {
            if (TestInfo.IsTimeMode()) return;

            TestInfo.Mode = enMode.Time15;

            sbtnMode.Select("time");

            tbTimer.Show();
            tbWordsCounter.Hide();

            NumberOfWords = 1000;
            CurrentWords = new string[NumberOfWords];

            sbtnTimeModes.BringToFront();

            ChangeNumberOfSeconds(15);
        }

        private void PerformBtnWordsClick()
        {
            if (TestInfo.IsWordsMode()) return;

            TestInfo.Mode = enMode.Words10;

            sbtnMode.Select("words");

            tbTimer.Hide();
            tbWordsCounter.Show();

            NumberOfSeconds = short.MaxValue;

            sbtnWordsModes.BringToFront();

            ChangeNumberOfWords(10);
        }

        private void PerformBtnRestartClick()
        {
            IsTestCompleted = false;
            tabs.SelectTab(tabTyping);

            ResetTest();
        }

        void ApplyDarkTheme(Chart chart)
        {
            chart.BackColor = Color.Black;

            var area = chart.ChartAreas[0];
            area.BackColor = Color.Black;

            area.AxisX.LabelStyle.ForeColor = Color.White;
            area.AxisY.LabelStyle.ForeColor = Color.White;

            area.AxisX.LineColor = Color.White;
            area.AxisY.LineColor = Color.White;

            area.AxisX.MajorGrid.LineColor = Color.White;
            area.AxisY.MajorGrid.LineColor = Color.White;

            area.AxisX.MajorTickMark.LineColor = Color.White;
            area.AxisY.MajorTickMark.LineColor = Color.White;

            area.AxisX.Interval = 1;

            foreach (Series s in chart.Series)
            {
                s.Color = Color.DodgerBlue;
                s.BorderColor = Color.DodgerBlue;
            }

        }

            Series series = new Series("WPM");
        private void ShowWPMChart()
        {

            List<double> ListWPM = TestRepository.ListWPM();

            var groupedData = new[]
            {
                new { Range = "21-40", Count = ListWPM.Count(n => n >= 21 && n <= 40) },
                new { Range = "41-60", Count = ListWPM.Count(n => n >= 41 && n <= 60) },
                new { Range = "61-80", Count = ListWPM.Count(n => n >= 61 && n <= 80) },
                new { Range = "81-100", Count = ListWPM.Count(n => n >= 81 && n <= 100) },
                new { Range = "101-120", Count = ListWPM.Count(n => n >= 101 && n <= 120) },
                new { Range = "121-140", Count = ListWPM.Count(n => n >= 121 && n <= 140) },
                new { Range = "141-160", Count = ListWPM.Count(n => n >= 141 && n <= 160) },
                new { Range = "161-180", Count = ListWPM.Count(n => n >= 161 && n <= 180) },
                new { Range = "181-200", Count = ListWPM.Count(n => n >= 181 && n <= 200) },
                new { Range = "201-220", Count = ListWPM.Count(n => n >= 201 && n <= 220) },
            };

            chartWPM.ChartAreas[0].AxisY.Minimum = 0;
            chartWPM.ChartAreas[0].AxisY.Interval = 50;

            foreach (var item in groupedData)
            {
                series.Points.AddXY(item.Range, item.Count);
            }

            chartWPM.ChartAreas[0].AxisY.Maximum = groupedData.Max(e=>e.Count) + 50;

            chartWPM.Series.Add(series);

            ApplyDarkTheme(chartWPM);
        }

        private void ShowProfile()
        {
            tabs.SelectedTab = tabProfile;

            ResetTest(true);

            ShowWPMChart();

            lbProfileTimeTyping.Text = TestRepository.TotalTimeTyping().ToString(@"hh\:mm\:ss");
            lbProfileTestsStarted.Text = TestRepository.TestsStartedCount().ToString();
            lbProfileTestsCompleted.Text = TestRepository.TestsCompletedCount("English").ToString();

            lbProfileAverageWPM.Text = TestRepository.GetAverageWPM("English").ToString("F0");
            lbProfileAverageWPMLast10Tests.Text = TestRepository.GetAverageWPM("English", 10).ToString("F0");


            lbProfileAverageAccuracy.Text = TestRepository.GetAverageAccuracy("English").ToString("F0")+"%";
            lbProfileAverageAccuracyLast10Tests.Text = TestRepository.GetAverageAccuracy("English",10).ToString("F0")+"%";



            (double Words10WPM, double Words10Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Words10);

            lbProfileWords10WPM.Text = Words10WPM.ToString("F0");
            lbProfileWords10Acc.Text = Words10Accuracy.ToString("F0") + "%";

            (double Words25WPM, double Words25Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Words25);

            lbProfileWords25WPM.Text = Words25WPM.ToString("F0");
            lbProfileWords25Acc.Text = Words25Accuracy.ToString("F0") + "%";

            (double Words50WPM, double Words50Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Words50);

            lbProfileWords50WPM.Text = Words50WPM.ToString("F0");
            lbProfileWords50Acc.Text = Words50Accuracy.ToString("F0") + "%";

            (double Words100WPM, double Words100Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Words100);

            lbProfileWords100WPM.Text = Words100WPM.ToString("F0");
            lbProfileWords100Acc.Text = Words100Accuracy.ToString("F0") + "%";



            (double Time15WPM, double Time15Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Time15);

            lbProfileTime15WPM.Text = Time15WPM.ToString("F0");
            lbProfileTime15Acc.Text = Time15Accuracy.ToString("F0") + "%";

            (double Time30WPM, double Time30Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Time30);

            lbProfileTime30WPM.Text = Time30WPM.ToString("F0");
            lbProfileTime30Acc.Text = Time30Accuracy.ToString("F0") + "%";

            (double Time60WPM, double Time60Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Time60);

            lbProfileTime60WPM.Text = Time60WPM.ToString("F0");
            lbProfileTime60Acc.Text = Time60Accuracy.ToString("F0") + "%";

            (double Time120WPM, double Time120Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy("English", enMode.Time120);

            lbProfileTime120WPM.Text = Time120WPM.ToString("F0");
            lbProfileTime120Acc.Text = Time120Accuracy.ToString("F0") + "%";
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
            t.Interval = 100;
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

        private void CustomizeToolTip()
        {
            toolTip.BackColor = this.BackColor;
            toolTip.ForeColor = color( Settings.CountersColor );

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
