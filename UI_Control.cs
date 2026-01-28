using System;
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

            sbtnMode.BackColor = this.BackColor;
            sbtnTimeModes.BackColor = this.BackColor;
            sbtnWordsModes.BackColor = this.BackColor;

            sbtnMode.NotSelectedColor = this.BackColor;
            sbtnTimeModes.NotSelectedColor = this.BackColor;
            sbtnWordsModes.NotSelectedColor = this.BackColor;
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
            if (TestInfo.Mode.IsTimeMode())
            {
                sbtnMode.SelectedColor = color(Settings.MainColor);
                sbtnTimeModes.SelectedColor = color(Settings.MainColor);
            }
            else
            {
                sbtnMode.SelectedColor = color(Settings.MainColor);
                sbtnWordsModes.SelectedColor = color(Settings.MainColor);
            }
        }

        private void PerformShowResultsButton()
        {
            dgvResults.DataSource = TestRepository.GetTypingTestsForShowing();

            dgvResults.GridColor = BackColor;
            dgvResults.ForeColor = color(Settings.MainColor);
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
            dgvResults.RowHeadersDefaultCellStyle.ForeColor = color(Settings.MainColor);

            dgvResults.RowHeadersVisible = false;

            dgvResults.RowsDefaultCellStyle.BackColor = BackColor;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(1,3,70);

            dgvResults.Font = new Font(this.Font.FontFamily, 16.5f);

            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvResults.RowTemplate.Height = 50;

            tabs.SelectTab(tabResultsTable);
            dgvResults.ClearSelection();
        }

        private void PerformBtnTimeClick(enMode Mode = enMode.Time15)
        {
            Settings.Mode = Mode;
            TestInfo.Mode = Mode;

            sbtnMode.Select("time");
            sbtnTimeModes.Select(((short)Mode).ToString());

            tbTimer.Show();
            tbWordsCounter.Hide();

            NumberOfWords = 1000;
            CurrentWords = new string[NumberOfWords];

            sbtnTimeModes.BringToFront();

            ChangeNumberOfSeconds(Mode);
        }

        private void PerformBtnWordsClick(enMode Mode = enMode.Words10)
        {
            Settings.Mode = Mode;
            TestInfo.Mode = Mode;

            sbtnMode.Select("words");
            sbtnWordsModes.Select(((short)Mode).ToString());

            tbTimer.Hide();
            tbWordsCounter.Show();

            NumberOfSeconds = short.MaxValue;

            sbtnWordsModes.BringToFront();

            ChangeNumberOfWords(Mode);
        }
        void ChangeMode(enMode NewMode)
        {
            if (NewMode.IsTimeMode())
                PerformBtnTimeClick(NewMode);
            else
                PerformBtnWordsClick(NewMode);
        }

        private void PerformBtnRestartClick()
        {
            IsTestCompleted = false;
            tabs.SelectTab(tabTyping);

            ResetTest();
        }

        void CustomizeChart(Chart chart)
        {
            Color BackColor = this.BackColor;
            Color FontColor = color(Settings.CountersColor);

            chart.BackColor = BackColor;

            var area = chart.ChartAreas[0];
            area.BackColor = BackColor;

            area.AxisX.LabelStyle.ForeColor = FontColor;
            area.AxisY.LabelStyle.ForeColor = FontColor;

            area.AxisX.LineColor = FontColor;
            area.AxisY.LineColor = FontColor;

            area.AxisX.MajorGrid.LineColor = FontColor;
            area.AxisY.MajorGrid.LineColor = FontColor;

            area.AxisX.MajorTickMark.LineColor = FontColor;
            area.AxisY.MajorTickMark.LineColor = FontColor;

            area.AxisX.Interval = 1;

            foreach (Series s in chart.Series)
            {
                s.Color = FontColor;
                s.BorderColor = FontColor;
            }

            area.AxisY.TitleForeColor = FontColor;
            area.AxisY.TitleFont = new Font("Segoe UI", 14);
            area.AxisY.LabelStyle.Format = "0";
        }

        private void ShowWPMGroupChart(List<double> sourceListWPM)
        {
            if (chartWPMGroup.Series[0].Points.Count > 0)
                chartWPMGroup.Series[0].Points.Clear();

            CustomizeChart(chartWPMGroup);

            if (sourceListWPM.Count == 0)
                return;

            // X-Axis
            double minWPM = 20, maxWPM = sourceListWPM.Max() +20, intervalWPM = 20;
            var wpmGroups = Charting.GetWPMGroupChart(sourceListWPM, minWPM, maxWPM, intervalWPM);

            foreach (var group in wpmGroups)
                chartWPMGroup.Series[0].Points.AddXY(group.Range, group.Count);


            // Y-Axis
            var MaxCount = Math.Round((double)(wpmGroups.Max(e => e.Count)/10) *10,2);

            chartWPMGroup.ChartAreas[0].AxisY.Minimum = 0;
            chartWPMGroup.ChartAreas[0].AxisY.Maximum = (int)Math.Ceiling(MaxCount) + 50;

            foreach (DataPoint point in chartWPMGroup.Series[0].Points)
                point.ToolTip = point.YValues[0].ToString();
        }

        private void ShowWPMChart(List<double> sourceListWPM)
        {
            if (chartWPM.Series[0].Points.Count > 0)
                chartWPM.Series[0].Points.Clear();

            CustomizeChart(chartWPM);

            if (sourceListWPM.Count == 0)
                return;

            // X-Axis

            foreach (double WPM in sourceListWPM)
                chartWPM.Series[0].Points.Add(WPM);

            chartWPM.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartWPM.ChartAreas[0].AxisX.MinorGrid.Enabled = false;
            chartWPM.ChartAreas[0].AxisX.Interval = 1;
            chartWPM.ChartAreas[0].AxisX.LabelStyle.Enabled = false;

            var series = chartWPM.Series[0];

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 2;

            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 6;

            // Y-Axis
            var MaxCount = Math.Round((double)(sourceListWPM.Max() / 10) * 10, 2);

            chartWPM.ChartAreas[0].AxisY.Minimum = 0;
            chartWPM.ChartAreas[0].AxisY.Maximum = (int)Math.Ceiling(MaxCount) + 20;
            chartWPM.ChartAreas[0].AxisY.Title = "WPM";

            foreach (DataPoint point in chartWPM.Series[0].Points)
                point.ToolTip = point.YValues[0].ToString();
        }

        private void ShowProfile()
        {
            tabs.SelectedTab = tabProfile;

            ResetTest(true);

            List<double> sourceListWPM = TestRepository.ListWPM();

            sourceListWPM = sourceListWPM.Where(WPM => WPM > 10).ToList();

            // Show only last 100 record.
            ShowWPMChart(sourceListWPM.Skip(Math.Max(0,sourceListWPM.Count-100)).ToList());

            ShowWPMGroupChart(sourceListWPM);

            lbProfileCurrentStreak.Text = $"Current streak: {TestRepository.CurrentStreak()} days";
            lbProfileTimeTyping.Text = TestRepository.TotalTimeTyping().ToString(@"hh\:mm\:ss");
            lbProfileTestsStarted.Text = TestRepository.TestsStartedCount().ToString();
            lbProfileTestsCompleted.Text = TestRepository.TestsCompletedCount("English").ToString();
            lbProfileTotalWords.Text = TestRepository.TotalWordsTyped().ToString();
            lbProfileTotalCharacters.Text = TestRepository.TotalCharactersTyped().ToString();

            lbProfileAverageWPM.Text = TestRepository.GetAverageWPM("English").ToString("F0");
            lbProfileAverageWPMLast10Tests.Text = TestRepository.GetAverageWPM("English", 10).ToString("F0");

            lbProfileAverageAccuracy.Text = TestRepository.GetAverageAccuracy("English").ToString("F0")+"%";
            lbProfileAverageAccuracyLast10Tests.Text = TestRepository.GetAverageAccuracy("English",10).ToString("F0")+"%";

            lbProfileAverageRaw.Text = TestRepository.GetAverageRawWPM("English").ToString("F0");
            lbProfileAverageRawLast10Tests.Text = TestRepository.GetAverageRawWPM("English",10).ToString("F0");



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

            UpdateFontColor(flpnlProfile, color(Settings.CountersColor));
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

        private void CustomizeToolTip(float FontSize = 16)
        {
            // Enable custom drawing
            toolTip.OwnerDraw = true;

            toolTip.Draw += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", FontSize, FontStyle.Bold)) // larger font
                {
                    m.Graphics.FillRectangle(new SolidBrush(toolTip.BackColor), m.Bounds);
                    m.Graphics.DrawString(m.ToolTipText, f, new SolidBrush(toolTip.ForeColor), m.Bounds);
                }
            };

            toolTip.Popup += (s, m) =>
            {
                using (Font f = new Font("Segoe UI", FontSize, FontStyle.Bold))
                {
                    Size size = TextRenderer.MeasureText(toolTip.GetToolTip(m.AssociatedControl), f);
                    m.ToolTipSize = new Size(size.Width + 10, size.Height + 10);
                }
            };
        }


        void ShowToolTip(string Text,Control Control,int X, int Y)
        {
            toolTip.ForeColor = Control.ForeColor;
            toolTip.BackColor = Control.BackColor;
            toolTip.Show(Text, Control, X, Y);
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
