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
        void CustomizeChart(Chart chart)
        {
            Color BackColor = this.BackColor;
            Color FontColor = color(Settings.MainColor);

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
            double minWPM = 20, maxWPM = sourceListWPM.Max() + 20, intervalWPM = 20;
            var wpmGroups = Charting.GetWPMGroupChart(sourceListWPM, minWPM, maxWPM, intervalWPM);

            foreach (var group in wpmGroups)
                chartWPMGroup.Series[0].Points.AddXY(group.Range, group.Count);


            // Y-Axis
            var MaxCount = Math.Round((double)(wpmGroups.Max(e => e.Count) / 10) * 10, 2);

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
            tabs.SelectTab(tabProfile);

            ResetTest(true);

            string Lang = Settings.Language;


            int Streak = TestRepository.CurrentStreak();
            lbProfileCurrentStreak.Text = $"Current streak: {Streak} day" + $"{(Streak==1?"":"s")}";

            lbProfilePlayingSince.Text = $"Playing since: ";
            TestInfo FirstTest = TestRepository.GetTests(null,false,1).FirstOrDefault();
            if (FirstTest != null)
                lbProfilePlayingSince.Text += FirstTest.TestDate.ToString("d");
            else
                lbProfilePlayingSince.Text += "not yet";

            lbProfileTimeTyping.Text = TestRepository.TotalTimeTyping().ToString(@"hh\:mm\:ss");
            lbProfileTestsStarted.Text = TestRepository.TestsStartedCount().ToString();
            lbProfileTestsCompleted.Text = TestRepository.TestsCompletedCount(null,null).ToString();
            lbProfileTotalWords.Text = TestRepository.TotalWordsTyped().ToString();
            lbProfileTotalCharacters.Text = TestRepository.TotalCharactersTyped().ToString();

            lbProfileAverageWPM.Text = TestRepository.GetAverage(Lang,"WPM").ToString("F0");
            lbProfileAverageWPMLast10Tests.Text = TestRepository.GetAverage(Lang,"WPM", 10).ToString("F0");

            lbProfileAverageAccuracy.Text = TestRepository.GetAverage(Lang,"Accuracy").ToString("F0") + "%";
            lbProfileAverageAccuracyLast10Tests.Text = TestRepository.GetAverage(Lang,"Accuracy",10).ToString("F0") + "%";

            lbProfileAverageRaw.Text = TestRepository.GetAverage(Lang,"RawWPM").ToString("F0");
            lbProfileAverageRawLast10Tests.Text = TestRepository.GetAverage(Lang,"RawWPM",10).ToString("F0");



            (double Words10WPM, double Words10Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Words10);

            lbProfileWords10WPM.Text = Words10WPM.ToString("F0");
            lbProfileWords10Acc.Text = Words10Accuracy.ToString("F0") + "%";

            (double Words25WPM, double Words25Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Words25);

            lbProfileWords25WPM.Text = Words25WPM.ToString("F0");
            lbProfileWords25Acc.Text = Words25Accuracy.ToString("F0") + "%";

            (double Words50WPM, double Words50Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Words50);

            lbProfileWords50WPM.Text = Words50WPM.ToString("F0");
            lbProfileWords50Acc.Text = Words50Accuracy.ToString("F0") + "%";

            (double Words100WPM, double Words100Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Words100);

            lbProfileWords100WPM.Text = Words100WPM.ToString("F0");
            lbProfileWords100Acc.Text = Words100Accuracy.ToString("F0") + "%";



            (double Time15WPM, double Time15Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Time15);

            lbProfileTime15WPM.Text = Time15WPM.ToString("F0");
            lbProfileTime15Acc.Text = Time15Accuracy.ToString("F0") + "%";

            (double Time30WPM, double Time30Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Time30);

            lbProfileTime30WPM.Text = Time30WPM.ToString("F0");
            lbProfileTime30Acc.Text = Time30Accuracy.ToString("F0") + "%";

            (double Time60WPM, double Time60Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Time60);

            lbProfileTime60WPM.Text = Time60WPM.ToString("F0");
            lbProfileTime60Acc.Text = Time60Accuracy.ToString("F0") + "%";

            (double Time120WPM, double Time120Accuracy) = TestRepository.GetMaxWPMAndHisAccuracy(Lang, enMode.Time120);

            lbProfileTime120WPM.Text = Time120WPM.ToString("F0");
            lbProfileTime120Acc.Text = Time120Accuracy.ToString("F0") + "%";

            gbProfileTime.Text = $"Best ( time | {Settings.Language} )";
            gbProfileWords.Text = $"Best ( words | {Settings.Language} )";
            gbStatistics.Text = $"Statistics ( {Settings.Language} )";


            List<double> sourceListWPM = TestRepository.ListWPM();

            // Show only last 100 record.
            ShowWPMChart(sourceListWPM.Skip(Math.Max(0, sourceListWPM.Count - 100)).ToList());

            ShowWPMGroupChart(sourceListWPM);

            UpdateControlTreeFontColor(flpnlProfile, color(Settings.MainColor));
            llbShowAllHistory.LinkColor = color(Settings.MainColor);
        }

        private void PerformShowHistoryButton()
        {
            dgvResults.DataSource = TestRepository.GetTypingTestsForShowing();

            Color BackColor = this.BackColor;
            Color FontColor = color(Settings.CountersColor);


            dgvResults.GridColor = BackColor;
            dgvResults.ForeColor = FontColor;
            dgvResults.BackgroundColor = BackColor;
            dgvResults.DefaultCellStyle.BackColor = BackColor;

            dgvResults.EnableHeadersVisualStyles = false;

            dgvResults.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvResults.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = BackColor;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = color(Settings.MainColor);

            dgvResults.RowHeadersVisible = false;

            dgvResults.RowsDefaultCellStyle.BackColor = BackColor;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(1, 3, 70);

            dgvResults.Font = new Font(this.Font.FontFamily, 16.5f);

            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvResults.RowTemplate.Height = 50;

            tabs.SelectTab(tabResultsTable);
            dgvResults.ClearSelection();
        }
    }
}
