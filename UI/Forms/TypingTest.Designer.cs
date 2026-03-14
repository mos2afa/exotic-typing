using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using CustomControls;

namespace Typing_Test
{
    partial class TypingTest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        /// 

        public class BorderlessTabControl : TabControl
        {
            protected override void WndProc(ref Message m)
            {
                const int TCM_ADJUSTRECT = 0x1328;

                if (m.Msg == TCM_ADJUSTRECT && !IsInDesignMode())
                {
                    m.Result = (IntPtr)1;  // Hides tab headers at runtime
                    return;
                }

                base.WndProc(ref m);
            }

            private bool IsInDesignMode()
            {
                return
                    LicenseManager.UsageMode == LicenseUsageMode.Designtime
                    || (Site != null && Site.DesignMode);
            }
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TypingTest));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend7 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend8 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tbTimer = new System.Windows.Forms.TextBox();
            this.tbLiveWPM = new System.Windows.Forms.TextBox();
            this.rtbCapsLock = new System.Windows.Forms.RichTextBox();
            this.tbWordsCounter = new System.Windows.Forms.TextBox();
            this.btnExportResultsToExcel = new System.Windows.Forms.Button();
            this.btnClearResults = new System.Windows.Forms.Button();
            this.tUpdateUI = new System.Windows.Forms.Timer(this.components);
            this.sfdExportResultsToExcel = new System.Windows.Forms.SaveFileDialog();
            this.tabResult = new System.Windows.Forms.TabPage();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.pbBest = new System.Windows.Forms.PictureBox();
            this.rtbRawWPM = new System.Windows.Forms.RichTextBox();
            this.rtbRawWord = new System.Windows.Forms.RichTextBox();
            this.rtbTestType = new System.Windows.Forms.RichTextBox();
            this.rtbTestTypeWord = new System.Windows.Forms.RichTextBox();
            this.rtbWordsWord = new System.Windows.Forms.RichTextBox();
            this.rtbWordsCounter = new System.Windows.Forms.RichTextBox();
            this.rtbCharactersWord = new System.Windows.Forms.RichTextBox();
            this.rtbCharacters = new System.Windows.Forms.RichTextBox();
            this.rtbDuration = new System.Windows.Forms.RichTextBox();
            this.rtbTimeWord = new System.Windows.Forms.RichTextBox();
            this.rtbAccuracyWord = new System.Windows.Forms.RichTextBox();
            this.rtbAccuracy = new System.Windows.Forms.RichTextBox();
            this.rtbWPMWord = new System.Windows.Forms.RichTextBox();
            this.rtbFinalWPM = new System.Windows.Forms.RichTextBox();
            this.tabResultsTable = new System.Windows.Forms.TabPage();
            this.btnBackToProfile = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.flpnlSettings = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.lbKeyHighlightDurationValue = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.tkbKeyHighlightDuration = new System.Windows.Forms.TrackBar();
            this.label47 = new System.Windows.Forms.Label();
            this.llbDevelopedBy = new System.Windows.Forms.LinkLabel();
            this.gbHotKeys = new System.Windows.Forms.GroupBox();
            this.label46 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbExportSettings = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.lbResetDefaultSettings = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.lbImportSettings = new System.Windows.Forms.Button();
            this.sbtnTypeBarVisible = new CustomControls.SegmentedButton();
            this.sbtnQuickRestart = new CustomControls.SegmentedButton();
            this.label14 = new System.Windows.Forms.Label();
            this.sbtnLiveWPM = new CustomControls.SegmentedButton();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.sbtnKeyboard = new CustomControls.SegmentedButton();
            this.label2 = new System.Windows.Forms.Label();
            this.cbLanguage = new System.Windows.Forms.ComboBox();
            this.clrbtnKeyhighlight = new CustomControls.ColorButton();
            this.label1 = new System.Windows.Forms.Label();
            this.clrbtnBack = new CustomControls.ColorButton();
            this.clrbtnCounters = new CustomControls.ColorButton();
            this.clrbtnTypeBarFont = new CustomControls.ColorButton();
            this.clrbtnWrongWord = new CustomControls.ColorButton();
            this.clrbtnCorrectWord = new CustomControls.ColorButton();
            this.clrbtnCurrentWord = new CustomControls.ColorButton();
            this.clrbtnFont = new CustomControls.ColorButton();
            this.clrbtnMain = new CustomControls.ColorButton();
            this.lbWrongWordColor = new System.Windows.Forms.Label();
            this.lbCorrectWordColor = new System.Windows.Forms.Label();
            this.lbCurrentWordColor = new System.Windows.Forms.Label();
            this.lbFormBackColor = new System.Windows.Forms.Label();
            this.lbFontColor = new System.Windows.Forms.Label();
            this.lbChangeSelectColor = new System.Windows.Forms.Label();
            this.tabTyping = new System.Windows.Forms.TabPage();
            this.pnlKeyboard = new System.Windows.Forms.Panel();
            this.lbSlash = new System.Windows.Forms.Label();
            this.lbPeriod = new System.Windows.Forms.Label();
            this.lbComma = new System.Windows.Forms.Label();
            this.lbM = new System.Windows.Forms.Label();
            this.lbN = new System.Windows.Forms.Label();
            this.lbB = new System.Windows.Forms.Label();
            this.lbV = new System.Windows.Forms.Label();
            this.lbC = new System.Windows.Forms.Label();
            this.lbX = new System.Windows.Forms.Label();
            this.lbZ = new System.Windows.Forms.Label();
            this.lbCloseBracket = new System.Windows.Forms.Label();
            this.lbOpenBracket = new System.Windows.Forms.Label();
            this.lbP = new System.Windows.Forms.Label();
            this.lbO = new System.Windows.Forms.Label();
            this.lbI = new System.Windows.Forms.Label();
            this.lbU = new System.Windows.Forms.Label();
            this.lbY = new System.Windows.Forms.Label();
            this.lbT = new System.Windows.Forms.Label();
            this.lbR = new System.Windows.Forms.Label();
            this.lbE = new System.Windows.Forms.Label();
            this.lbW = new System.Windows.Forms.Label();
            this.lbQ = new System.Windows.Forms.Label();
            this.lbQuote = new System.Windows.Forms.Label();
            this.lbSemiColon = new System.Windows.Forms.Label();
            this.lbL = new System.Windows.Forms.Label();
            this.lbK = new System.Windows.Forms.Label();
            this.lbJ = new System.Windows.Forms.Label();
            this.lbH = new System.Windows.Forms.Label();
            this.lbG = new System.Windows.Forms.Label();
            this.lbF = new System.Windows.Forms.Label();
            this.lbD = new System.Windows.Forms.Label();
            this.lbS = new System.Windows.Forms.Label();
            this.lbA = new System.Windows.Forms.Label();
            this.lbSpace = new System.Windows.Forms.Label();
            this.rtbWords = new System.Windows.Forms.RichTextBox();
            this.tabs = new Typing_Test.TypingTest.BorderlessTabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.flpnlProfile = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label28 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.chartWPMGroup = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbProfilePlayingSince = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label31 = new System.Windows.Forms.Label();
            this.lbProfileTotalCharacters = new System.Windows.Forms.Label();
            this.lbProfileTotalWords = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.llbShowAllHistory = new System.Windows.Forms.LinkLabel();
            this.lbProfileCurrentStreak = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lbProfileTimeTyping = new System.Windows.Forms.Label();
            this.lbProfileTestsCompleted = new System.Windows.Forms.Label();
            this.lbProfileTestsStarted = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.gbProfileTime = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbProfileTime120Acc = new System.Windows.Forms.Label();
            this.lbProfileTime60Acc = new System.Windows.Forms.Label();
            this.lbProfileTime30Acc = new System.Windows.Forms.Label();
            this.lbProfileTime15Acc = new System.Windows.Forms.Label();
            this.lbProfileTime120WPM = new System.Windows.Forms.Label();
            this.lbProfileTime60WPM = new System.Windows.Forms.Label();
            this.lbProfileTime30WPM = new System.Windows.Forms.Label();
            this.lbProfileTime15WPM = new System.Windows.Forms.Label();
            this.gbProfileWords = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbProfileWords100Acc = new System.Windows.Forms.Label();
            this.lbProfileWords50Acc = new System.Windows.Forms.Label();
            this.lbProfileWords25Acc = new System.Windows.Forms.Label();
            this.lbProfileWords10Acc = new System.Windows.Forms.Label();
            this.lbProfileWords100WPM = new System.Windows.Forms.Label();
            this.lbProfileWords50WPM = new System.Windows.Forms.Label();
            this.lbProfileWords25WPM = new System.Windows.Forms.Label();
            this.lbProfileWords10WPM = new System.Windows.Forms.Label();
            this.gbStatistics = new System.Windows.Forms.GroupBox();
            this.lbProfileAverageRawLast10Tests = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.lbProfileAverageAccuracyLast10Tests = new System.Windows.Forms.Label();
            this.lbProfileAverageAccuracy = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lbProfileAverageRaw = new System.Windows.Forms.Label();
            this.lbProfileAverageWPMLast10Tests = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lbProfileAverageWPM = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.chartWPM = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel3 = new System.Windows.Forms.Panel();
            this.sbtnMode = new CustomControls.SegmentedButton();
            this.sbtnTimeModes = new CustomControls.SegmentedButton();
            this.sbtnWordsModes = new CustomControls.SegmentedButton();
            this.btnTyping = new System.Windows.Forms.PictureBox();
            this.btnProfile = new System.Windows.Forms.PictureBox();
            this.btnFullScreen = new System.Windows.Forms.PictureBox();
            this.btnSettings = new System.Windows.Forms.PictureBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.tbType = new Typing_Test.RoundedTextBox();
            this.tabResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbBest)).BeginInit();
            this.tabResultsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.tabSettings.SuspendLayout();
            this.flpnlSettings.SuspendLayout();
            this.pnlSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbKeyHighlightDuration)).BeginInit();
            this.gbHotKeys.SuspendLayout();
            this.tabTyping.SuspendLayout();
            this.pnlKeyboard.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.flpnlProfile.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartWPMGroup)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.gbProfileTime.SuspendLayout();
            this.gbProfileWords.SuspendLayout();
            this.gbStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartWPM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnTyping)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFullScreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).BeginInit();
            this.SuspendLayout();
            // 
            // tbTimer
            // 
            this.tbTimer.BackColor = System.Drawing.Color.DodgerBlue;
            this.tbTimer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTimer.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.tbTimer, "tbTimer");
            this.tbTimer.ForeColor = System.Drawing.Color.DeepPink;
            this.tbTimer.Name = "tbTimer";
            this.tbTimer.ReadOnly = true;
            this.tbTimer.TabStop = false;
            this.tbTimer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // tbLiveWPM
            // 
            this.tbLiveWPM.BackColor = System.Drawing.Color.DodgerBlue;
            this.tbLiveWPM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbLiveWPM.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.tbLiveWPM, "tbLiveWPM");
            this.tbLiveWPM.ForeColor = System.Drawing.Color.DeepPink;
            this.tbLiveWPM.Name = "tbLiveWPM";
            this.tbLiveWPM.ReadOnly = true;
            this.tbLiveWPM.TabStop = false;
            this.tbLiveWPM.BackColorChanged += new System.EventHandler(this.tbLiveWPM_BackColorChanged);
            this.tbLiveWPM.ForeColorChanged += new System.EventHandler(this.tbLiveWPM_ForeColorChanged);
            this.tbLiveWPM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbCapsLock
            // 
            resources.ApplyResources(this.rtbCapsLock, "rtbCapsLock");
            this.rtbCapsLock.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbCapsLock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCapsLock.Cursor = System.Windows.Forms.Cursors.Default;
            this.rtbCapsLock.ForeColor = System.Drawing.Color.Black;
            this.rtbCapsLock.Name = "rtbCapsLock";
            this.rtbCapsLock.ReadOnly = true;
            this.rtbCapsLock.TabStop = false;
            this.rtbCapsLock.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // tbWordsCounter
            // 
            this.tbWordsCounter.BackColor = System.Drawing.Color.DodgerBlue;
            this.tbWordsCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbWordsCounter.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.tbWordsCounter, "tbWordsCounter");
            this.tbWordsCounter.ForeColor = System.Drawing.Color.DeepPink;
            this.tbWordsCounter.Name = "tbWordsCounter";
            this.tbWordsCounter.ReadOnly = true;
            this.tbWordsCounter.TabStop = false;
            this.tbWordsCounter.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // btnExportResultsToExcel
            // 
            resources.ApplyResources(this.btnExportResultsToExcel, "btnExportResultsToExcel");
            this.btnExportResultsToExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportResultsToExcel.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btnExportResultsToExcel.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnExportResultsToExcel.Name = "btnExportResultsToExcel";
            this.btnExportResultsToExcel.TabStop = false;
            this.btnExportResultsToExcel.Click += new System.EventHandler(this.lbExportResultsToExcel_Click);
            // 
            // btnClearResults
            // 
            resources.ApplyResources(this.btnClearResults, "btnClearResults");
            this.btnClearResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearResults.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btnClearResults.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnClearResults.Name = "btnClearResults";
            this.btnClearResults.TabStop = false;
            this.btnClearResults.Click += new System.EventHandler(this.lbClearResults_Click_1);
            // 
            // tUpdateUI
            // 
            this.tUpdateUI.Interval = 1000;
            this.tUpdateUI.Tick += new System.EventHandler(this.tUpdateUI_Tick);
            // 
            // tabResult
            // 
            this.tabResult.BackColor = System.Drawing.Color.Black;
            this.tabResult.Controls.Add(this.btnRepeat);
            this.tabResult.Controls.Add(this.pbBest);
            this.tabResult.Controls.Add(this.rtbRawWPM);
            this.tabResult.Controls.Add(this.rtbRawWord);
            this.tabResult.Controls.Add(this.rtbTestType);
            this.tabResult.Controls.Add(this.rtbTestTypeWord);
            this.tabResult.Controls.Add(this.rtbWordsWord);
            this.tabResult.Controls.Add(this.rtbWordsCounter);
            this.tabResult.Controls.Add(this.rtbCharactersWord);
            this.tabResult.Controls.Add(this.rtbCharacters);
            this.tabResult.Controls.Add(this.rtbDuration);
            this.tabResult.Controls.Add(this.rtbTimeWord);
            this.tabResult.Controls.Add(this.rtbAccuracyWord);
            this.tabResult.Controls.Add(this.rtbAccuracy);
            this.tabResult.Controls.Add(this.rtbWPMWord);
            this.tabResult.Controls.Add(this.rtbFinalWPM);
            resources.ApplyResources(this.tabResult, "tabResult");
            this.tabResult.Name = "tabResult";
            // 
            // btnRepeat
            // 
            resources.ApplyResources(this.btnRepeat, "btnRepeat");
            this.btnRepeat.BackColor = System.Drawing.Color.Black;
            this.btnRepeat.BackgroundImage = global::Typing_Test.Properties.Resources.Repeat2;
            this.btnRepeat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepeat.ForeColor = System.Drawing.Color.Black;
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.UseVisualStyleBackColor = false;
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            this.btnRepeat.GotFocus += new System.EventHandler(this.btnRepeat_MouseEnter);
            this.btnRepeat.LostFocus += new System.EventHandler(this.Controls_MouseLeave);
            this.btnRepeat.MouseEnter += new System.EventHandler(this.btnRepeat_MouseEnter);
            this.btnRepeat.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // pbBest
            // 
            this.pbBest.BackColor = System.Drawing.Color.Black;
            this.pbBest.Cursor = System.Windows.Forms.Cursors.Default;
            this.pbBest.Image = global::Typing_Test.Properties.Resources.blackStar;
            resources.ApplyResources(this.pbBest, "pbBest");
            this.pbBest.Name = "pbBest";
            this.pbBest.TabStop = false;
            this.pbBest.MouseEnter += new System.EventHandler(this.pbBest_MouseEnter);
            this.pbBest.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbRawWPM
            // 
            this.rtbRawWPM.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbRawWPM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbRawWPM.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbRawWPM, "rtbRawWPM");
            this.rtbRawWPM.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbRawWPM.Name = "rtbRawWPM";
            this.rtbRawWPM.ReadOnly = true;
            this.rtbRawWPM.TabStop = false;
            this.rtbRawWPM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbRawWPM.MouseEnter += new System.EventHandler(this.rtbRawWPM_MouseEnter);
            this.rtbRawWPM.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbRawWord
            // 
            this.rtbRawWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbRawWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbRawWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbRawWord, "rtbRawWord");
            this.rtbRawWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbRawWord.Name = "rtbRawWord";
            this.rtbRawWord.ReadOnly = true;
            this.rtbRawWord.TabStop = false;
            this.rtbRawWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbTestType
            // 
            this.rtbTestType.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbTestType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbTestType.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbTestType, "rtbTestType");
            this.rtbTestType.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbTestType.Name = "rtbTestType";
            this.rtbTestType.ReadOnly = true;
            this.rtbTestType.TabStop = false;
            this.rtbTestType.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbTestTypeWord
            // 
            this.rtbTestTypeWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbTestTypeWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbTestTypeWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbTestTypeWord, "rtbTestTypeWord");
            this.rtbTestTypeWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbTestTypeWord.Name = "rtbTestTypeWord";
            this.rtbTestTypeWord.ReadOnly = true;
            this.rtbTestTypeWord.TabStop = false;
            this.rtbTestTypeWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbWordsWord
            // 
            this.rtbWordsWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbWordsWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbWordsWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbWordsWord, "rtbWordsWord");
            this.rtbWordsWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbWordsWord.Name = "rtbWordsWord";
            this.rtbWordsWord.ReadOnly = true;
            this.rtbWordsWord.TabStop = false;
            this.rtbWordsWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbWordsCounter
            // 
            this.rtbWordsCounter.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbWordsCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbWordsCounter.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbWordsCounter, "rtbWordsCounter");
            this.rtbWordsCounter.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbWordsCounter.Name = "rtbWordsCounter";
            this.rtbWordsCounter.ReadOnly = true;
            this.rtbWordsCounter.TabStop = false;
            this.rtbWordsCounter.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbWordsCounter.MouseEnter += new System.EventHandler(this.rtbWordsCounter_MouseEnter);
            this.rtbWordsCounter.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbCharactersWord
            // 
            this.rtbCharactersWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbCharactersWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCharactersWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbCharactersWord, "rtbCharactersWord");
            this.rtbCharactersWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbCharactersWord.Name = "rtbCharactersWord";
            this.rtbCharactersWord.ReadOnly = true;
            this.rtbCharactersWord.TabStop = false;
            this.rtbCharactersWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbCharacters
            // 
            this.rtbCharacters.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbCharacters.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCharacters.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbCharacters, "rtbCharacters");
            this.rtbCharacters.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbCharacters.Name = "rtbCharacters";
            this.rtbCharacters.ReadOnly = true;
            this.rtbCharacters.TabStop = false;
            this.rtbCharacters.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbCharacters.MouseEnter += new System.EventHandler(this.rtbCharacters_MouseEnter);
            this.rtbCharacters.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbDuration
            // 
            this.rtbDuration.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbDuration.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbDuration.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbDuration, "rtbDuration");
            this.rtbDuration.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbDuration.Name = "rtbDuration";
            this.rtbDuration.ReadOnly = true;
            this.rtbDuration.TabStop = false;
            this.rtbDuration.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbDuration.MouseEnter += new System.EventHandler(this.rtbDuration_MouseEnter);
            this.rtbDuration.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbTimeWord
            // 
            this.rtbTimeWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbTimeWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbTimeWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbTimeWord, "rtbTimeWord");
            this.rtbTimeWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbTimeWord.Name = "rtbTimeWord";
            this.rtbTimeWord.ReadOnly = true;
            this.rtbTimeWord.TabStop = false;
            this.rtbTimeWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbAccuracyWord
            // 
            this.rtbAccuracyWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbAccuracyWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbAccuracyWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbAccuracyWord, "rtbAccuracyWord");
            this.rtbAccuracyWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbAccuracyWord.Name = "rtbAccuracyWord";
            this.rtbAccuracyWord.ReadOnly = true;
            this.rtbAccuracyWord.TabStop = false;
            this.rtbAccuracyWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbAccuracy
            // 
            this.rtbAccuracy.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbAccuracy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbAccuracy.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbAccuracy, "rtbAccuracy");
            this.rtbAccuracy.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbAccuracy.Name = "rtbAccuracy";
            this.rtbAccuracy.ReadOnly = true;
            this.rtbAccuracy.TabStop = false;
            this.rtbAccuracy.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbAccuracy.MouseEnter += new System.EventHandler(this.rtbAccuracy_MouseEnter);
            this.rtbAccuracy.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // rtbWPMWord
            // 
            this.rtbWPMWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbWPMWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbWPMWord.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbWPMWord, "rtbWPMWord");
            this.rtbWPMWord.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbWPMWord.Name = "rtbWPMWord";
            this.rtbWPMWord.ReadOnly = true;
            this.rtbWPMWord.TabStop = false;
            this.rtbWPMWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // rtbFinalWPM
            // 
            this.rtbFinalWPM.BackColor = System.Drawing.Color.DodgerBlue;
            this.rtbFinalWPM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbFinalWPM.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.rtbFinalWPM, "rtbFinalWPM");
            this.rtbFinalWPM.ForeColor = System.Drawing.Color.DeepPink;
            this.rtbFinalWPM.Name = "rtbFinalWPM";
            this.rtbFinalWPM.ReadOnly = true;
            this.rtbFinalWPM.TabStop = false;
            this.rtbFinalWPM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            this.rtbFinalWPM.MouseEnter += new System.EventHandler(this.rtbFinalWPM_MouseEnter);
            this.rtbFinalWPM.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // tabResultsTable
            // 
            this.tabResultsTable.BackColor = System.Drawing.Color.Black;
            this.tabResultsTable.Controls.Add(this.btnBackToProfile);
            this.tabResultsTable.Controls.Add(this.dgvResults);
            this.tabResultsTable.Controls.Add(this.btnClearResults);
            this.tabResultsTable.Controls.Add(this.btnExportResultsToExcel);
            resources.ApplyResources(this.tabResultsTable, "tabResultsTable");
            this.tabResultsTable.Name = "tabResultsTable";
            // 
            // btnBackToProfile
            // 
            this.btnBackToProfile.BackgroundImage = global::Typing_Test.Properties.Resources.back;
            resources.ApplyResources(this.btnBackToProfile, "btnBackToProfile");
            this.btnBackToProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToProfile.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btnBackToProfile.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnBackToProfile.Name = "btnBackToProfile";
            this.btnBackToProfile.Click += new System.EventHandler(this.btnBackToProfile_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToOrderColumns = true;
            resources.ApplyResources(this.dgvResults, "dgvResults");
            this.dgvResults.BackgroundColor = System.Drawing.Color.DimGray;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.GridColor = System.Drawing.Color.Blue;
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowTemplate.Height = 24;
            this.dgvResults.TabStop = false;
            // 
            // tabSettings
            // 
            this.tabSettings.BackColor = System.Drawing.Color.Black;
            this.tabSettings.Controls.Add(this.flpnlSettings);
            resources.ApplyResources(this.tabSettings, "tabSettings");
            this.tabSettings.Name = "tabSettings";
            // 
            // flpnlSettings
            // 
            resources.ApplyResources(this.flpnlSettings, "flpnlSettings");
            this.flpnlSettings.BackColor = System.Drawing.Color.Black;
            this.flpnlSettings.Controls.Add(this.pnlSettings);
            this.flpnlSettings.Name = "flpnlSettings";
            // 
            // pnlSettings
            // 
            this.pnlSettings.BackColor = System.Drawing.Color.Black;
            this.pnlSettings.Controls.Add(this.lbKeyHighlightDurationValue);
            this.pnlSettings.Controls.Add(this.label48);
            this.pnlSettings.Controls.Add(this.tkbKeyHighlightDuration);
            this.pnlSettings.Controls.Add(this.label47);
            this.pnlSettings.Controls.Add(this.llbDevelopedBy);
            this.pnlSettings.Controls.Add(this.gbHotKeys);
            this.pnlSettings.Controls.Add(this.label3);
            this.pnlSettings.Controls.Add(this.lbExportSettings);
            this.pnlSettings.Controls.Add(this.label16);
            this.pnlSettings.Controls.Add(this.lbResetDefaultSettings);
            this.pnlSettings.Controls.Add(this.label15);
            this.pnlSettings.Controls.Add(this.lbImportSettings);
            this.pnlSettings.Controls.Add(this.sbtnTypeBarVisible);
            this.pnlSettings.Controls.Add(this.sbtnQuickRestart);
            this.pnlSettings.Controls.Add(this.label14);
            this.pnlSettings.Controls.Add(this.sbtnLiveWPM);
            this.pnlSettings.Controls.Add(this.label13);
            this.pnlSettings.Controls.Add(this.label12);
            this.pnlSettings.Controls.Add(this.sbtnKeyboard);
            this.pnlSettings.Controls.Add(this.label2);
            this.pnlSettings.Controls.Add(this.cbLanguage);
            this.pnlSettings.Controls.Add(this.clrbtnKeyhighlight);
            this.pnlSettings.Controls.Add(this.label1);
            this.pnlSettings.Controls.Add(this.clrbtnBack);
            this.pnlSettings.Controls.Add(this.clrbtnCounters);
            this.pnlSettings.Controls.Add(this.clrbtnTypeBarFont);
            this.pnlSettings.Controls.Add(this.clrbtnWrongWord);
            this.pnlSettings.Controls.Add(this.clrbtnCorrectWord);
            this.pnlSettings.Controls.Add(this.clrbtnCurrentWord);
            this.pnlSettings.Controls.Add(this.clrbtnFont);
            this.pnlSettings.Controls.Add(this.clrbtnMain);
            this.pnlSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.pnlSettings, "pnlSettings");
            this.pnlSettings.Name = "pnlSettings";
            // 
            // lbKeyHighlightDurationValue
            // 
            resources.ApplyResources(this.lbKeyHighlightDurationValue, "lbKeyHighlightDurationValue");
            this.lbKeyHighlightDurationValue.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbKeyHighlightDurationValue.Name = "lbKeyHighlightDurationValue";
            // 
            // label48
            // 
            resources.ApplyResources(this.label48, "label48");
            this.label48.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label48.Name = "label48";
            // 
            // tkbKeyHighlightDuration
            // 
            resources.ApplyResources(this.tkbKeyHighlightDuration, "tkbKeyHighlightDuration");
            this.tkbKeyHighlightDuration.LargeChange = 200;
            this.tkbKeyHighlightDuration.Maximum = 1000;
            this.tkbKeyHighlightDuration.Minimum = 20;
            this.tkbKeyHighlightDuration.Name = "tkbKeyHighlightDuration";
            this.tkbKeyHighlightDuration.SmallChange = 5;
            this.tkbKeyHighlightDuration.TabStop = false;
            this.tkbKeyHighlightDuration.TickFrequency = 100;
            this.tkbKeyHighlightDuration.Value = 100;
            this.tkbKeyHighlightDuration.Scroll += new System.EventHandler(this.tkbKeyboardHighlightMilliseconds_Scroll);
            // 
            // label47
            // 
            resources.ApplyResources(this.label47, "label47");
            this.label47.Name = "label47";
            // 
            // llbDevelopedBy
            // 
            resources.ApplyResources(this.llbDevelopedBy, "llbDevelopedBy");
            this.llbDevelopedBy.Name = "llbDevelopedBy";
            this.llbDevelopedBy.TabStop = true;
            this.llbDevelopedBy.UseCompatibleTextRendering = true;
            this.llbDevelopedBy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbDevelopedBy_LinkClicked);
            // 
            // gbHotKeys
            // 
            this.gbHotKeys.BackColor = System.Drawing.Color.Black;
            this.gbHotKeys.Controls.Add(this.label46);
            this.gbHotKeys.Controls.Add(this.label45);
            this.gbHotKeys.Controls.Add(this.label41);
            this.gbHotKeys.Controls.Add(this.label42);
            this.gbHotKeys.Controls.Add(this.label43);
            this.gbHotKeys.Controls.Add(this.label44);
            this.gbHotKeys.Controls.Add(this.label37);
            this.gbHotKeys.Controls.Add(this.label38);
            this.gbHotKeys.Controls.Add(this.label39);
            this.gbHotKeys.Controls.Add(this.label40);
            this.gbHotKeys.Controls.Add(this.label36);
            this.gbHotKeys.Controls.Add(this.label35);
            this.gbHotKeys.Controls.Add(this.label33);
            this.gbHotKeys.Controls.Add(this.label32);
            this.gbHotKeys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbHotKeys, "gbHotKeys");
            this.gbHotKeys.ForeColor = System.Drawing.Color.White;
            this.gbHotKeys.Name = "gbHotKeys";
            this.gbHotKeys.TabStop = false;
            // 
            // label46
            // 
            resources.ApplyResources(this.label46, "label46");
            this.label46.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label46.Name = "label46";
            // 
            // label45
            // 
            resources.ApplyResources(this.label45, "label45");
            this.label45.BackColor = System.Drawing.Color.White;
            this.label45.ForeColor = System.Drawing.Color.Black;
            this.label45.Name = "label45";
            // 
            // label41
            // 
            this.label41.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.label41, "label41");
            this.label41.ForeColor = System.Drawing.Color.Black;
            this.label41.Name = "label41";
            // 
            // label42
            // 
            resources.ApplyResources(this.label42, "label42");
            this.label42.BackColor = System.Drawing.Color.White;
            this.label42.ForeColor = System.Drawing.Color.Black;
            this.label42.Name = "label42";
            // 
            // label43
            // 
            resources.ApplyResources(this.label43, "label43");
            this.label43.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label43.Name = "label43";
            // 
            // label44
            // 
            resources.ApplyResources(this.label44, "label44");
            this.label44.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label44.Name = "label44";
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.label37, "label37");
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.Name = "label37";
            // 
            // label38
            // 
            resources.ApplyResources(this.label38, "label38");
            this.label38.BackColor = System.Drawing.Color.White;
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.Name = "label38";
            // 
            // label39
            // 
            resources.ApplyResources(this.label39, "label39");
            this.label39.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label39.Name = "label39";
            // 
            // label40
            // 
            resources.ApplyResources(this.label40, "label40");
            this.label40.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label40.Name = "label40";
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.label36, "label36");
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.Name = "label36";
            // 
            // label35
            // 
            resources.ApplyResources(this.label35, "label35");
            this.label35.BackColor = System.Drawing.Color.White;
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.Name = "label35";
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label33.Name = "label33";
            // 
            // label32
            // 
            resources.ApplyResources(this.label32, "label32");
            this.label32.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label32.Name = "label32";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label3.Name = "label3";
            // 
            // lbExportSettings
            // 
            resources.ApplyResources(this.lbExportSettings, "lbExportSettings");
            this.lbExportSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbExportSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbExportSettings.Name = "lbExportSettings";
            this.lbExportSettings.TabStop = false;
            this.lbExportSettings.Click += new System.EventHandler(this.lbExportSettings_Click);
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label16.Name = "label16";
            // 
            // lbResetDefaultSettings
            // 
            resources.ApplyResources(this.lbResetDefaultSettings, "lbResetDefaultSettings");
            this.lbResetDefaultSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbResetDefaultSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbResetDefaultSettings.Name = "lbResetDefaultSettings";
            this.lbResetDefaultSettings.TabStop = false;
            this.lbResetDefaultSettings.Click += new System.EventHandler(this.lbResetDefaultSettings_Click);
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label15.Name = "label15";
            // 
            // lbImportSettings
            // 
            resources.ApplyResources(this.lbImportSettings, "lbImportSettings");
            this.lbImportSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbImportSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbImportSettings.Name = "lbImportSettings";
            this.lbImportSettings.TabStop = false;
            this.lbImportSettings.Click += new System.EventHandler(this.lbImportSettings_Click);
            // 
            // sbtnTypeBarVisible
            // 
            this.sbtnTypeBarVisible.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.sbtnTypeBarVisible, "sbtnTypeBarVisible");
            this.sbtnTypeBarVisible.Items = new string[] {
        "Off",
        "On"};
            this.sbtnTypeBarVisible.Name = "sbtnTypeBarVisible";
            this.sbtnTypeBarVisible.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnTypeBarVisible.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnTypeBarVisible.SelectedItem = "Off";
            this.sbtnTypeBarVisible.SelectedIndexChanged += new System.EventHandler(this.sbtnTypeBarVisible_SelectedIndexChanged);
            // 
            // sbtnQuickRestart
            // 
            this.sbtnQuickRestart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.sbtnQuickRestart, "sbtnQuickRestart");
            this.sbtnQuickRestart.Items = new string[] {
        "Off",
        "Tab",
        "Enter"};
            this.sbtnQuickRestart.Name = "sbtnQuickRestart";
            this.sbtnQuickRestart.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnQuickRestart.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnQuickRestart.SelectedItem = "Off";
            this.sbtnQuickRestart.SelectedIndexChanged += new System.EventHandler(this.sbtnQuickRestart_SelectedIndexChanged);
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label14.Name = "label14";
            // 
            // sbtnLiveWPM
            // 
            this.sbtnLiveWPM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.sbtnLiveWPM, "sbtnLiveWPM");
            this.sbtnLiveWPM.Items = new string[] {
        "Off",
        "On"};
            this.sbtnLiveWPM.Name = "sbtnLiveWPM";
            this.sbtnLiveWPM.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnLiveWPM.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnLiveWPM.SelectedItem = "Off";
            this.sbtnLiveWPM.SelectedIndexChanged += new System.EventHandler(this.sbtnLiveWPM_SelectedIndexChanged);
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label13.Name = "label13";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label12.Name = "label12";
            // 
            // sbtnKeyboard
            // 
            this.sbtnKeyboard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.sbtnKeyboard, "sbtnKeyboard");
            this.sbtnKeyboard.Items = new string[] {
        "Off",
        "Static",
        "React",
        "Next"};
            this.sbtnKeyboard.Name = "sbtnKeyboard";
            this.sbtnKeyboard.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnKeyboard.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnKeyboard.SelectedItem = "Off";
            this.sbtnKeyboard.SelectedIndexChanged += new System.EventHandler(this.sbtnKeyboard_SelectedIndexChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label2.Name = "label2";
            // 
            // cbLanguage
            // 
            this.cbLanguage.BackColor = System.Drawing.Color.Black;
            this.cbLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbLanguage.DisplayMember = "0";
            this.cbLanguage.DropDownHeight = 250;
            this.cbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLanguage.DropDownWidth = 265;
            resources.ApplyResources(this.cbLanguage, "cbLanguage");
            this.cbLanguage.ForeColor = System.Drawing.Color.DodgerBlue;
            this.cbLanguage.FormattingEnabled = true;
            this.cbLanguage.Name = "cbLanguage";
            this.cbLanguage.Sorted = true;
            this.cbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbLanguage_SelectedIndexChanged);
            // 
            // clrbtnKeyhighlight
            // 
            this.clrbtnKeyhighlight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnKeyhighlight.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnKeyhighlight.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.clrbtnKeyhighlight, "clrbtnKeyhighlight");
            this.clrbtnKeyhighlight.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnKeyhighlight.Name = "clrbtnKeyhighlight";
            this.clrbtnKeyhighlight.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnKeyhighlight.Click += new System.EventHandler(this.clrbtnKeyhighlight_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Name = "label1";
            // 
            // clrbtnBack
            // 
            resources.ApplyResources(this.clrbtnBack, "clrbtnBack");
            this.clrbtnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnBack.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnBack.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnBack.Name = "clrbtnBack";
            this.clrbtnBack.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnBack.Click += new System.EventHandler(this.lbChangeFormBackColor_Click);
            // 
            // clrbtnCounters
            // 
            this.clrbtnCounters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnCounters.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCounters.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.clrbtnCounters, "clrbtnCounters");
            this.clrbtnCounters.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCounters.Name = "clrbtnCounters";
            this.clrbtnCounters.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCounters.Click += new System.EventHandler(this.lbChangeCountersColor_Click);
            // 
            // clrbtnTypeBarFont
            // 
            resources.ApplyResources(this.clrbtnTypeBarFont, "clrbtnTypeBarFont");
            this.clrbtnTypeBarFont.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnTypeBarFont.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnTypeBarFont.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnTypeBarFont.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnTypeBarFont.Name = "clrbtnTypeBarFont";
            this.clrbtnTypeBarFont.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnTypeBarFont.Click += new System.EventHandler(this.lbChangetbTypeForeColor_Click);
            // 
            // clrbtnWrongWord
            // 
            resources.ApplyResources(this.clrbtnWrongWord, "clrbtnWrongWord");
            this.clrbtnWrongWord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnWrongWord.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnWrongWord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnWrongWord.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnWrongWord.Name = "clrbtnWrongWord";
            this.clrbtnWrongWord.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnWrongWord.Click += new System.EventHandler(this.lbChangeWrongWordColor_Click);
            // 
            // clrbtnCorrectWord
            // 
            resources.ApplyResources(this.clrbtnCorrectWord, "clrbtnCorrectWord");
            this.clrbtnCorrectWord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnCorrectWord.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCorrectWord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCorrectWord.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCorrectWord.Name = "clrbtnCorrectWord";
            this.clrbtnCorrectWord.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCorrectWord.Click += new System.EventHandler(this.lbChangeCorrectWordColor_Click);
            // 
            // clrbtnCurrentWord
            // 
            resources.ApplyResources(this.clrbtnCurrentWord, "clrbtnCurrentWord");
            this.clrbtnCurrentWord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnCurrentWord.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCurrentWord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCurrentWord.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCurrentWord.Name = "clrbtnCurrentWord";
            this.clrbtnCurrentWord.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnCurrentWord.Click += new System.EventHandler(this.lbChangeCurrentWordColor_Click);
            // 
            // clrbtnFont
            // 
            resources.ApplyResources(this.clrbtnFont, "clrbtnFont");
            this.clrbtnFont.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnFont.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnFont.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnFont.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnFont.Name = "clrbtnFont";
            this.clrbtnFont.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnFont.Click += new System.EventHandler(this.lbChangeForeColor_Click);
            // 
            // clrbtnMain
            // 
            resources.ApplyResources(this.clrbtnMain, "clrbtnMain");
            this.clrbtnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtnMain.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnMain.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnMain.ForeColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnMain.Name = "clrbtnMain";
            this.clrbtnMain.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.clrbtnMain.Click += new System.EventHandler(this.lbChangeMainColor_Click);
            // 
            // lbWrongWordColor
            // 
            resources.ApplyResources(this.lbWrongWordColor, "lbWrongWordColor");
            this.lbWrongWordColor.Name = "lbWrongWordColor";
            // 
            // lbCorrectWordColor
            // 
            resources.ApplyResources(this.lbCorrectWordColor, "lbCorrectWordColor");
            this.lbCorrectWordColor.Name = "lbCorrectWordColor";
            // 
            // lbCurrentWordColor
            // 
            resources.ApplyResources(this.lbCurrentWordColor, "lbCurrentWordColor");
            this.lbCurrentWordColor.Name = "lbCurrentWordColor";
            // 
            // lbFormBackColor
            // 
            resources.ApplyResources(this.lbFormBackColor, "lbFormBackColor");
            this.lbFormBackColor.Name = "lbFormBackColor";
            // 
            // lbFontColor
            // 
            resources.ApplyResources(this.lbFontColor, "lbFontColor");
            this.lbFontColor.Name = "lbFontColor";
            // 
            // lbChangeSelectColor
            // 
            resources.ApplyResources(this.lbChangeSelectColor, "lbChangeSelectColor");
            this.lbChangeSelectColor.Name = "lbChangeSelectColor";
            // 
            // tabTyping
            // 
            this.tabTyping.BackColor = System.Drawing.Color.Black;
            this.tabTyping.Controls.Add(this.pnlKeyboard);
            this.tabTyping.Controls.Add(this.rtbWords);
            resources.ApplyResources(this.tabTyping, "tabTyping");
            this.tabTyping.Name = "tabTyping";
            // 
            // pnlKeyboard
            // 
            resources.ApplyResources(this.pnlKeyboard, "pnlKeyboard");
            this.pnlKeyboard.BackColor = System.Drawing.Color.Black;
            this.pnlKeyboard.Controls.Add(this.lbSlash);
            this.pnlKeyboard.Controls.Add(this.lbPeriod);
            this.pnlKeyboard.Controls.Add(this.lbComma);
            this.pnlKeyboard.Controls.Add(this.lbM);
            this.pnlKeyboard.Controls.Add(this.lbN);
            this.pnlKeyboard.Controls.Add(this.lbB);
            this.pnlKeyboard.Controls.Add(this.lbV);
            this.pnlKeyboard.Controls.Add(this.lbC);
            this.pnlKeyboard.Controls.Add(this.lbX);
            this.pnlKeyboard.Controls.Add(this.lbZ);
            this.pnlKeyboard.Controls.Add(this.lbCloseBracket);
            this.pnlKeyboard.Controls.Add(this.lbOpenBracket);
            this.pnlKeyboard.Controls.Add(this.lbP);
            this.pnlKeyboard.Controls.Add(this.lbO);
            this.pnlKeyboard.Controls.Add(this.lbI);
            this.pnlKeyboard.Controls.Add(this.lbU);
            this.pnlKeyboard.Controls.Add(this.lbY);
            this.pnlKeyboard.Controls.Add(this.lbT);
            this.pnlKeyboard.Controls.Add(this.lbR);
            this.pnlKeyboard.Controls.Add(this.lbE);
            this.pnlKeyboard.Controls.Add(this.lbW);
            this.pnlKeyboard.Controls.Add(this.lbQ);
            this.pnlKeyboard.Controls.Add(this.lbQuote);
            this.pnlKeyboard.Controls.Add(this.lbSemiColon);
            this.pnlKeyboard.Controls.Add(this.lbL);
            this.pnlKeyboard.Controls.Add(this.lbK);
            this.pnlKeyboard.Controls.Add(this.lbJ);
            this.pnlKeyboard.Controls.Add(this.lbH);
            this.pnlKeyboard.Controls.Add(this.lbG);
            this.pnlKeyboard.Controls.Add(this.lbF);
            this.pnlKeyboard.Controls.Add(this.lbD);
            this.pnlKeyboard.Controls.Add(this.lbS);
            this.pnlKeyboard.Controls.Add(this.lbA);
            this.pnlKeyboard.Controls.Add(this.lbSpace);
            this.pnlKeyboard.Name = "pnlKeyboard";
            // 
            // lbSlash
            // 
            resources.ApplyResources(this.lbSlash, "lbSlash");
            this.lbSlash.BackColor = System.Drawing.Color.Black;
            this.lbSlash.ForeColor = System.Drawing.Color.White;
            this.lbSlash.Name = "lbSlash";
            // 
            // lbPeriod
            // 
            resources.ApplyResources(this.lbPeriod, "lbPeriod");
            this.lbPeriod.BackColor = System.Drawing.Color.Black;
            this.lbPeriod.ForeColor = System.Drawing.Color.White;
            this.lbPeriod.Name = "lbPeriod";
            // 
            // lbComma
            // 
            resources.ApplyResources(this.lbComma, "lbComma");
            this.lbComma.BackColor = System.Drawing.Color.Black;
            this.lbComma.ForeColor = System.Drawing.Color.White;
            this.lbComma.Name = "lbComma";
            // 
            // lbM
            // 
            resources.ApplyResources(this.lbM, "lbM");
            this.lbM.BackColor = System.Drawing.Color.Black;
            this.lbM.ForeColor = System.Drawing.Color.White;
            this.lbM.Name = "lbM";
            // 
            // lbN
            // 
            resources.ApplyResources(this.lbN, "lbN");
            this.lbN.BackColor = System.Drawing.Color.Black;
            this.lbN.ForeColor = System.Drawing.Color.White;
            this.lbN.Name = "lbN";
            // 
            // lbB
            // 
            resources.ApplyResources(this.lbB, "lbB");
            this.lbB.BackColor = System.Drawing.Color.Black;
            this.lbB.ForeColor = System.Drawing.Color.White;
            this.lbB.Name = "lbB";
            // 
            // lbV
            // 
            resources.ApplyResources(this.lbV, "lbV");
            this.lbV.BackColor = System.Drawing.Color.Black;
            this.lbV.ForeColor = System.Drawing.Color.White;
            this.lbV.Name = "lbV";
            // 
            // lbC
            // 
            resources.ApplyResources(this.lbC, "lbC");
            this.lbC.BackColor = System.Drawing.Color.Black;
            this.lbC.ForeColor = System.Drawing.Color.White;
            this.lbC.Name = "lbC";
            // 
            // lbX
            // 
            resources.ApplyResources(this.lbX, "lbX");
            this.lbX.BackColor = System.Drawing.Color.Black;
            this.lbX.ForeColor = System.Drawing.Color.White;
            this.lbX.Name = "lbX";
            // 
            // lbZ
            // 
            resources.ApplyResources(this.lbZ, "lbZ");
            this.lbZ.BackColor = System.Drawing.Color.Black;
            this.lbZ.ForeColor = System.Drawing.Color.White;
            this.lbZ.Name = "lbZ";
            // 
            // lbCloseBracket
            // 
            resources.ApplyResources(this.lbCloseBracket, "lbCloseBracket");
            this.lbCloseBracket.BackColor = System.Drawing.Color.Black;
            this.lbCloseBracket.ForeColor = System.Drawing.Color.White;
            this.lbCloseBracket.Name = "lbCloseBracket";
            // 
            // lbOpenBracket
            // 
            resources.ApplyResources(this.lbOpenBracket, "lbOpenBracket");
            this.lbOpenBracket.BackColor = System.Drawing.Color.Black;
            this.lbOpenBracket.ForeColor = System.Drawing.Color.White;
            this.lbOpenBracket.Name = "lbOpenBracket";
            // 
            // lbP
            // 
            resources.ApplyResources(this.lbP, "lbP");
            this.lbP.BackColor = System.Drawing.Color.Black;
            this.lbP.ForeColor = System.Drawing.Color.White;
            this.lbP.Name = "lbP";
            // 
            // lbO
            // 
            resources.ApplyResources(this.lbO, "lbO");
            this.lbO.BackColor = System.Drawing.Color.Black;
            this.lbO.ForeColor = System.Drawing.Color.White;
            this.lbO.Name = "lbO";
            // 
            // lbI
            // 
            resources.ApplyResources(this.lbI, "lbI");
            this.lbI.BackColor = System.Drawing.Color.Black;
            this.lbI.ForeColor = System.Drawing.Color.White;
            this.lbI.Name = "lbI";
            // 
            // lbU
            // 
            resources.ApplyResources(this.lbU, "lbU");
            this.lbU.BackColor = System.Drawing.Color.Black;
            this.lbU.ForeColor = System.Drawing.Color.White;
            this.lbU.Name = "lbU";
            // 
            // lbY
            // 
            resources.ApplyResources(this.lbY, "lbY");
            this.lbY.BackColor = System.Drawing.Color.Black;
            this.lbY.ForeColor = System.Drawing.Color.White;
            this.lbY.Name = "lbY";
            // 
            // lbT
            // 
            resources.ApplyResources(this.lbT, "lbT");
            this.lbT.BackColor = System.Drawing.Color.Black;
            this.lbT.ForeColor = System.Drawing.Color.White;
            this.lbT.Name = "lbT";
            // 
            // lbR
            // 
            resources.ApplyResources(this.lbR, "lbR");
            this.lbR.BackColor = System.Drawing.Color.Black;
            this.lbR.ForeColor = System.Drawing.Color.White;
            this.lbR.Name = "lbR";
            // 
            // lbE
            // 
            resources.ApplyResources(this.lbE, "lbE");
            this.lbE.BackColor = System.Drawing.Color.Black;
            this.lbE.ForeColor = System.Drawing.Color.White;
            this.lbE.Name = "lbE";
            // 
            // lbW
            // 
            resources.ApplyResources(this.lbW, "lbW");
            this.lbW.BackColor = System.Drawing.Color.Black;
            this.lbW.ForeColor = System.Drawing.Color.White;
            this.lbW.Name = "lbW";
            // 
            // lbQ
            // 
            resources.ApplyResources(this.lbQ, "lbQ");
            this.lbQ.BackColor = System.Drawing.Color.Black;
            this.lbQ.ForeColor = System.Drawing.Color.White;
            this.lbQ.Name = "lbQ";
            // 
            // lbQuote
            // 
            resources.ApplyResources(this.lbQuote, "lbQuote");
            this.lbQuote.BackColor = System.Drawing.Color.Black;
            this.lbQuote.ForeColor = System.Drawing.Color.White;
            this.lbQuote.Name = "lbQuote";
            // 
            // lbSemiColon
            // 
            resources.ApplyResources(this.lbSemiColon, "lbSemiColon");
            this.lbSemiColon.BackColor = System.Drawing.Color.Black;
            this.lbSemiColon.ForeColor = System.Drawing.Color.White;
            this.lbSemiColon.Name = "lbSemiColon";
            // 
            // lbL
            // 
            resources.ApplyResources(this.lbL, "lbL");
            this.lbL.BackColor = System.Drawing.Color.Black;
            this.lbL.ForeColor = System.Drawing.Color.White;
            this.lbL.Name = "lbL";
            // 
            // lbK
            // 
            resources.ApplyResources(this.lbK, "lbK");
            this.lbK.BackColor = System.Drawing.Color.Black;
            this.lbK.ForeColor = System.Drawing.Color.White;
            this.lbK.Name = "lbK";
            // 
            // lbJ
            // 
            resources.ApplyResources(this.lbJ, "lbJ");
            this.lbJ.BackColor = System.Drawing.Color.Black;
            this.lbJ.ForeColor = System.Drawing.Color.White;
            this.lbJ.Name = "lbJ";
            // 
            // lbH
            // 
            resources.ApplyResources(this.lbH, "lbH");
            this.lbH.BackColor = System.Drawing.Color.Black;
            this.lbH.ForeColor = System.Drawing.Color.White;
            this.lbH.Name = "lbH";
            // 
            // lbG
            // 
            resources.ApplyResources(this.lbG, "lbG");
            this.lbG.BackColor = System.Drawing.Color.Black;
            this.lbG.ForeColor = System.Drawing.Color.White;
            this.lbG.Name = "lbG";
            // 
            // lbF
            // 
            resources.ApplyResources(this.lbF, "lbF");
            this.lbF.BackColor = System.Drawing.Color.Black;
            this.lbF.ForeColor = System.Drawing.Color.White;
            this.lbF.Name = "lbF";
            // 
            // lbD
            // 
            resources.ApplyResources(this.lbD, "lbD");
            this.lbD.BackColor = System.Drawing.Color.Black;
            this.lbD.ForeColor = System.Drawing.Color.White;
            this.lbD.Name = "lbD";
            // 
            // lbS
            // 
            resources.ApplyResources(this.lbS, "lbS");
            this.lbS.BackColor = System.Drawing.Color.Black;
            this.lbS.ForeColor = System.Drawing.Color.White;
            this.lbS.Name = "lbS";
            // 
            // lbA
            // 
            resources.ApplyResources(this.lbA, "lbA");
            this.lbA.BackColor = System.Drawing.Color.Black;
            this.lbA.ForeColor = System.Drawing.Color.White;
            this.lbA.Name = "lbA";
            // 
            // lbSpace
            // 
            this.lbSpace.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbSpace, "lbSpace");
            this.lbSpace.ForeColor = System.Drawing.Color.White;
            this.lbSpace.Name = "lbSpace";
            // 
            // rtbWords
            // 
            resources.ApplyResources(this.rtbWords, "rtbWords");
            this.rtbWords.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(24)))));
            this.rtbWords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbWords.Cursor = System.Windows.Forms.Cursors.Default;
            this.rtbWords.DetectUrls = false;
            this.rtbWords.ForeColor = System.Drawing.Color.White;
            this.rtbWords.Name = "rtbWords";
            this.rtbWords.ReadOnly = true;
            this.rtbWords.TabStop = false;
            this.rtbWords.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // tabs
            // 
            resources.ApplyResources(this.tabs, "tabs");
            this.tabs.Controls.Add(this.tabTyping);
            this.tabs.Controls.Add(this.tabSettings);
            this.tabs.Controls.Add(this.tabResultsTable);
            this.tabs.Controls.Add(this.tabResult);
            this.tabs.Controls.Add(this.tabProfile);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.TabStop = false;
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.tabs_SelectedIndexChanged);
            // 
            // tabProfile
            // 
            this.tabProfile.BackColor = System.Drawing.Color.Black;
            this.tabProfile.Controls.Add(this.flpnlProfile);
            resources.ApplyResources(this.tabProfile, "tabProfile");
            this.tabProfile.Name = "tabProfile";
            // 
            // flpnlProfile
            // 
            resources.ApplyResources(this.flpnlProfile, "flpnlProfile");
            this.flpnlProfile.BackColor = System.Drawing.Color.Black;
            this.flpnlProfile.Controls.Add(this.panel2);
            this.flpnlProfile.Controls.Add(this.panel3);
            this.flpnlProfile.Name = "flpnlProfile";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.label28);
            this.panel2.Controls.Add(this.label27);
            this.panel2.Controls.Add(this.chartWPMGroup);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.gbProfileTime);
            this.panel2.Controls.Add(this.gbProfileWords);
            this.panel2.Controls.Add(this.gbStatistics);
            this.panel2.Controls.Add(this.chartWPM);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // label28
            // 
            resources.ApplyResources(this.label28, "label28");
            this.label28.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label28.Name = "label28";
            // 
            // label27
            // 
            resources.ApplyResources(this.label27, "label27");
            this.label27.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label27.Name = "label27";
            // 
            // chartWPMGroup
            // 
            chartArea7.Name = "ChartArea1";
            this.chartWPMGroup.ChartAreas.Add(chartArea7);
            legend7.Name = "Legend1";
            this.chartWPMGroup.Legends.Add(legend7);
            resources.ApplyResources(this.chartWPMGroup, "chartWPMGroup");
            this.chartWPMGroup.Name = "chartWPMGroup";
            series7.ChartArea = "ChartArea1";
            series7.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series7.Legend = "Legend1";
            series7.Name = "Number of tests";
            this.chartWPMGroup.Series.Add(series7);
            this.chartWPMGroup.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbProfilePlayingSince);
            this.groupBox2.Controls.Add(this.panel7);
            this.groupBox2.Controls.Add(this.panel6);
            this.groupBox2.Controls.Add(this.panel5);
            this.groupBox2.Controls.Add(this.label31);
            this.groupBox2.Controls.Add(this.lbProfileTotalCharacters);
            this.groupBox2.Controls.Add(this.lbProfileTotalWords);
            this.groupBox2.Controls.Add(this.label34);
            this.groupBox2.Controls.Add(this.llbShowAllHistory);
            this.groupBox2.Controls.Add(this.lbProfileCurrentStreak);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.label25);
            this.groupBox2.Controls.Add(this.lbProfileTimeTyping);
            this.groupBox2.Controls.Add(this.lbProfileTestsCompleted);
            this.groupBox2.Controls.Add(this.lbProfileTestsStarted);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // lbProfilePlayingSince
            // 
            resources.ApplyResources(this.lbProfilePlayingSince, "lbProfilePlayingSince");
            this.lbProfilePlayingSince.Name = "lbProfilePlayingSince";
            this.lbProfilePlayingSince.MouseEnter += new System.EventHandler(this.lbProfilePlayingSince_MouseEnter);
            this.lbProfilePlayingSince.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.panel7, "panel7");
            this.panel7.Name = "panel7";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.Name = "panel6";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Name = "panel5";
            // 
            // label31
            // 
            resources.ApplyResources(this.label31, "label31");
            this.label31.Name = "label31";
            // 
            // lbProfileTotalCharacters
            // 
            resources.ApplyResources(this.lbProfileTotalCharacters, "lbProfileTotalCharacters");
            this.lbProfileTotalCharacters.Name = "lbProfileTotalCharacters";
            this.lbProfileTotalCharacters.MouseEnter += new System.EventHandler(this.lbProfileTotalCharacters_MouseEnter);
            this.lbProfileTotalCharacters.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // lbProfileTotalWords
            // 
            resources.ApplyResources(this.lbProfileTotalWords, "lbProfileTotalWords");
            this.lbProfileTotalWords.Name = "lbProfileTotalWords";
            this.lbProfileTotalWords.MouseEnter += new System.EventHandler(this.lbProfileTotalWords_MouseEnter);
            this.lbProfileTotalWords.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // label34
            // 
            resources.ApplyResources(this.label34, "label34");
            this.label34.Name = "label34";
            // 
            // llbShowAllHistory
            // 
            resources.ApplyResources(this.llbShowAllHistory, "llbShowAllHistory");
            this.llbShowAllHistory.LinkColor = System.Drawing.Color.DodgerBlue;
            this.llbShowAllHistory.Name = "llbShowAllHistory";
            this.llbShowAllHistory.TabStop = true;
            this.llbShowAllHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbShowAllHistory_LinkClicked);
            // 
            // lbProfileCurrentStreak
            // 
            resources.ApplyResources(this.lbProfileCurrentStreak, "lbProfileCurrentStreak");
            this.lbProfileCurrentStreak.Name = "lbProfileCurrentStreak";
            this.lbProfileCurrentStreak.MouseEnter += new System.EventHandler(this.lbProfileCurrentStreak_MouseEnter);
            this.lbProfileCurrentStreak.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // label24
            // 
            resources.ApplyResources(this.label24, "label24");
            this.label24.Name = "label24";
            // 
            // label25
            // 
            resources.ApplyResources(this.label25, "label25");
            this.label25.Name = "label25";
            // 
            // lbProfileTimeTyping
            // 
            resources.ApplyResources(this.lbProfileTimeTyping, "lbProfileTimeTyping");
            this.lbProfileTimeTyping.Name = "lbProfileTimeTyping";
            this.lbProfileTimeTyping.MouseEnter += new System.EventHandler(this.lbProfileTimeTyping_MouseEnter);
            this.lbProfileTimeTyping.MouseLeave += new System.EventHandler(this.lbProfileTimeTyping_MouseLeave);
            // 
            // lbProfileTestsCompleted
            // 
            resources.ApplyResources(this.lbProfileTestsCompleted, "lbProfileTestsCompleted");
            this.lbProfileTestsCompleted.Name = "lbProfileTestsCompleted";
            this.lbProfileTestsCompleted.MouseEnter += new System.EventHandler(this.lbProfileTestsCompleted_MouseEnter);
            this.lbProfileTestsCompleted.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // lbProfileTestsStarted
            // 
            resources.ApplyResources(this.lbProfileTestsStarted, "lbProfileTestsStarted");
            this.lbProfileTestsStarted.Name = "lbProfileTestsStarted";
            this.lbProfileTestsStarted.MouseEnter += new System.EventHandler(this.lbProfileTestsStarted_MouseEnter);
            this.lbProfileTestsStarted.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // label19
            // 
            resources.ApplyResources(this.label19, "label19");
            this.label19.Name = "label19";
            // 
            // gbProfileTime
            // 
            this.gbProfileTime.Controls.Add(this.label7);
            this.gbProfileTime.Controls.Add(this.label6);
            this.gbProfileTime.Controls.Add(this.label5);
            this.gbProfileTime.Controls.Add(this.label4);
            this.gbProfileTime.Controls.Add(this.lbProfileTime120Acc);
            this.gbProfileTime.Controls.Add(this.lbProfileTime60Acc);
            this.gbProfileTime.Controls.Add(this.lbProfileTime30Acc);
            this.gbProfileTime.Controls.Add(this.lbProfileTime15Acc);
            this.gbProfileTime.Controls.Add(this.lbProfileTime120WPM);
            this.gbProfileTime.Controls.Add(this.lbProfileTime60WPM);
            this.gbProfileTime.Controls.Add(this.lbProfileTime30WPM);
            this.gbProfileTime.Controls.Add(this.lbProfileTime15WPM);
            this.gbProfileTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbProfileTime, "gbProfileTime");
            this.gbProfileTime.ForeColor = System.Drawing.Color.DodgerBlue;
            this.gbProfileTime.Name = "gbProfileTime";
            this.gbProfileTime.TabStop = false;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // lbProfileTime120Acc
            // 
            resources.ApplyResources(this.lbProfileTime120Acc, "lbProfileTime120Acc");
            this.lbProfileTime120Acc.Name = "lbProfileTime120Acc";
            // 
            // lbProfileTime60Acc
            // 
            resources.ApplyResources(this.lbProfileTime60Acc, "lbProfileTime60Acc");
            this.lbProfileTime60Acc.Name = "lbProfileTime60Acc";
            // 
            // lbProfileTime30Acc
            // 
            resources.ApplyResources(this.lbProfileTime30Acc, "lbProfileTime30Acc");
            this.lbProfileTime30Acc.Name = "lbProfileTime30Acc";
            // 
            // lbProfileTime15Acc
            // 
            resources.ApplyResources(this.lbProfileTime15Acc, "lbProfileTime15Acc");
            this.lbProfileTime15Acc.Name = "lbProfileTime15Acc";
            // 
            // lbProfileTime120WPM
            // 
            resources.ApplyResources(this.lbProfileTime120WPM, "lbProfileTime120WPM");
            this.lbProfileTime120WPM.Name = "lbProfileTime120WPM";
            // 
            // lbProfileTime60WPM
            // 
            resources.ApplyResources(this.lbProfileTime60WPM, "lbProfileTime60WPM");
            this.lbProfileTime60WPM.Name = "lbProfileTime60WPM";
            // 
            // lbProfileTime30WPM
            // 
            resources.ApplyResources(this.lbProfileTime30WPM, "lbProfileTime30WPM");
            this.lbProfileTime30WPM.Name = "lbProfileTime30WPM";
            // 
            // lbProfileTime15WPM
            // 
            resources.ApplyResources(this.lbProfileTime15WPM, "lbProfileTime15WPM");
            this.lbProfileTime15WPM.Name = "lbProfileTime15WPM";
            // 
            // gbProfileWords
            // 
            this.gbProfileWords.Controls.Add(this.label8);
            this.gbProfileWords.Controls.Add(this.label9);
            this.gbProfileWords.Controls.Add(this.label10);
            this.gbProfileWords.Controls.Add(this.label11);
            this.gbProfileWords.Controls.Add(this.lbProfileWords100Acc);
            this.gbProfileWords.Controls.Add(this.lbProfileWords50Acc);
            this.gbProfileWords.Controls.Add(this.lbProfileWords25Acc);
            this.gbProfileWords.Controls.Add(this.lbProfileWords10Acc);
            this.gbProfileWords.Controls.Add(this.lbProfileWords100WPM);
            this.gbProfileWords.Controls.Add(this.lbProfileWords50WPM);
            this.gbProfileWords.Controls.Add(this.lbProfileWords25WPM);
            this.gbProfileWords.Controls.Add(this.lbProfileWords10WPM);
            resources.ApplyResources(this.gbProfileWords, "gbProfileWords");
            this.gbProfileWords.ForeColor = System.Drawing.Color.DodgerBlue;
            this.gbProfileWords.Name = "gbProfileWords";
            this.gbProfileWords.TabStop = false;
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // lbProfileWords100Acc
            // 
            resources.ApplyResources(this.lbProfileWords100Acc, "lbProfileWords100Acc");
            this.lbProfileWords100Acc.Name = "lbProfileWords100Acc";
            // 
            // lbProfileWords50Acc
            // 
            resources.ApplyResources(this.lbProfileWords50Acc, "lbProfileWords50Acc");
            this.lbProfileWords50Acc.Name = "lbProfileWords50Acc";
            // 
            // lbProfileWords25Acc
            // 
            resources.ApplyResources(this.lbProfileWords25Acc, "lbProfileWords25Acc");
            this.lbProfileWords25Acc.Name = "lbProfileWords25Acc";
            // 
            // lbProfileWords10Acc
            // 
            resources.ApplyResources(this.lbProfileWords10Acc, "lbProfileWords10Acc");
            this.lbProfileWords10Acc.Name = "lbProfileWords10Acc";
            // 
            // lbProfileWords100WPM
            // 
            resources.ApplyResources(this.lbProfileWords100WPM, "lbProfileWords100WPM");
            this.lbProfileWords100WPM.Name = "lbProfileWords100WPM";
            // 
            // lbProfileWords50WPM
            // 
            resources.ApplyResources(this.lbProfileWords50WPM, "lbProfileWords50WPM");
            this.lbProfileWords50WPM.Name = "lbProfileWords50WPM";
            // 
            // lbProfileWords25WPM
            // 
            resources.ApplyResources(this.lbProfileWords25WPM, "lbProfileWords25WPM");
            this.lbProfileWords25WPM.Name = "lbProfileWords25WPM";
            // 
            // lbProfileWords10WPM
            // 
            resources.ApplyResources(this.lbProfileWords10WPM, "lbProfileWords10WPM");
            this.lbProfileWords10WPM.Name = "lbProfileWords10WPM";
            // 
            // gbStatistics
            // 
            this.gbStatistics.Controls.Add(this.lbProfileAverageRawLast10Tests);
            this.gbStatistics.Controls.Add(this.label23);
            this.gbStatistics.Controls.Add(this.label20);
            this.gbStatistics.Controls.Add(this.label30);
            this.gbStatistics.Controls.Add(this.label21);
            this.gbStatistics.Controls.Add(this.label26);
            this.gbStatistics.Controls.Add(this.lbProfileAverageAccuracyLast10Tests);
            this.gbStatistics.Controls.Add(this.lbProfileAverageAccuracy);
            this.gbStatistics.Controls.Add(this.label29);
            this.gbStatistics.Controls.Add(this.label22);
            this.gbStatistics.Controls.Add(this.lbProfileAverageRaw);
            this.gbStatistics.Controls.Add(this.lbProfileAverageWPMLast10Tests);
            this.gbStatistics.Controls.Add(this.label18);
            this.gbStatistics.Controls.Add(this.lbProfileAverageWPM);
            this.gbStatistics.Controls.Add(this.label17);
            resources.ApplyResources(this.gbStatistics, "gbStatistics");
            this.gbStatistics.ForeColor = System.Drawing.Color.DodgerBlue;
            this.gbStatistics.Name = "gbStatistics";
            this.gbStatistics.TabStop = false;
            // 
            // lbProfileAverageRawLast10Tests
            // 
            resources.ApplyResources(this.lbProfileAverageRawLast10Tests, "lbProfileAverageRawLast10Tests");
            this.lbProfileAverageRawLast10Tests.Name = "lbProfileAverageRawLast10Tests";
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.Name = "label20";
            // 
            // label30
            // 
            resources.ApplyResources(this.label30, "label30");
            this.label30.Name = "label30";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.Name = "label21";
            // 
            // label26
            // 
            resources.ApplyResources(this.label26, "label26");
            this.label26.Name = "label26";
            // 
            // lbProfileAverageAccuracyLast10Tests
            // 
            resources.ApplyResources(this.lbProfileAverageAccuracyLast10Tests, "lbProfileAverageAccuracyLast10Tests");
            this.lbProfileAverageAccuracyLast10Tests.Name = "lbProfileAverageAccuracyLast10Tests";
            // 
            // lbProfileAverageAccuracy
            // 
            resources.ApplyResources(this.lbProfileAverageAccuracy, "lbProfileAverageAccuracy");
            this.lbProfileAverageAccuracy.Name = "lbProfileAverageAccuracy";
            // 
            // label29
            // 
            resources.ApplyResources(this.label29, "label29");
            this.label29.Name = "label29";
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.Name = "label22";
            // 
            // lbProfileAverageRaw
            // 
            resources.ApplyResources(this.lbProfileAverageRaw, "lbProfileAverageRaw");
            this.lbProfileAverageRaw.Name = "lbProfileAverageRaw";
            // 
            // lbProfileAverageWPMLast10Tests
            // 
            resources.ApplyResources(this.lbProfileAverageWPMLast10Tests, "lbProfileAverageWPMLast10Tests");
            this.lbProfileAverageWPMLast10Tests.Name = "lbProfileAverageWPMLast10Tests";
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.Name = "label18";
            // 
            // lbProfileAverageWPM
            // 
            resources.ApplyResources(this.lbProfileAverageWPM, "lbProfileAverageWPM");
            this.lbProfileAverageWPM.Name = "lbProfileAverageWPM";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // chartWPM
            // 
            chartArea8.Name = "ChartArea1";
            this.chartWPM.ChartAreas.Add(chartArea8);
            legend8.Name = "Legend1";
            this.chartWPM.Legends.Add(legend8);
            resources.ApplyResources(this.chartWPM, "chartWPM");
            this.chartWPM.Name = "chartWPM";
            series8.ChartArea = "ChartArea1";
            series8.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series8.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series8.Legend = "Legend1";
            series8.Name = "WPM";
            series8.YValuesPerPoint = 2;
            this.chartWPM.Series.Add(series8);
            this.chartWPM.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // sbtnMode
            // 
            resources.ApplyResources(this.sbtnMode, "sbtnMode");
            this.sbtnMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sbtnMode.Items = new string[] {
        "time",
        "words"};
            this.sbtnMode.Name = "sbtnMode";
            this.sbtnMode.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnMode.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnMode.SelectedItem = "time";
            this.sbtnMode.SelectedIndexChanged += new System.EventHandler(this.sbtnMode_SelectedIndexChanged);
            // 
            // sbtnTimeModes
            // 
            resources.ApplyResources(this.sbtnTimeModes, "sbtnTimeModes");
            this.sbtnTimeModes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sbtnTimeModes.Items = new string[] {
        "15",
        "30",
        "60",
        "120"};
            this.sbtnTimeModes.Name = "sbtnTimeModes";
            this.sbtnTimeModes.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnTimeModes.SegmentSpacing = 3;
            this.sbtnTimeModes.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnTimeModes.SelectedItem = "15";
            this.sbtnTimeModes.SelectedIndexChanged += new System.EventHandler(this.sbtnTimeModes_SelectedIndexChanged);
            // 
            // sbtnWordsModes
            // 
            resources.ApplyResources(this.sbtnWordsModes, "sbtnWordsModes");
            this.sbtnWordsModes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sbtnWordsModes.Items = new string[] {
        "10",
        "25",
        "50",
        "100"};
            this.sbtnWordsModes.Name = "sbtnWordsModes";
            this.sbtnWordsModes.NotSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.sbtnWordsModes.SegmentSpacing = 3;
            this.sbtnWordsModes.SelectedColor = System.Drawing.Color.DodgerBlue;
            this.sbtnWordsModes.SelectedItem = "10";
            this.sbtnWordsModes.SelectedIndexChanged += new System.EventHandler(this.sbtnWordsModes_SelectedIndexChanged);
            // 
            // btnTyping
            // 
            resources.ApplyResources(this.btnTyping, "btnTyping");
            this.btnTyping.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTyping.Image = global::Typing_Test.Properties.Resources.keyboard;
            this.btnTyping.Name = "btnTyping";
            this.btnTyping.TabStop = false;
            this.btnTyping.Click += new System.EventHandler(this.btnTyping_Click);
            // 
            // btnProfile
            // 
            resources.ApplyResources(this.btnProfile, "btnProfile");
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.Image = global::Typing_Test.Properties.Resources.Profile;
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.TabStop = false;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnFullScreen
            // 
            resources.ApplyResources(this.btnFullScreen, "btnFullScreen");
            this.btnFullScreen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFullScreen.Image = global::Typing_Test.Properties.Resources.fullscreen;
            this.btnFullScreen.Name = "btnFullScreen";
            this.btnFullScreen.TabStop = false;
            this.btnFullScreen.Click += new System.EventHandler(this.btnFullScreen_Click);
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.Image = global::Typing_Test.Properties.Resources.setting;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.TabStop = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnRestart
            // 
            resources.ApplyResources(this.btnRestart, "btnRestart");
            this.btnRestart.BackgroundImage = global::Typing_Test.Properties.Resources.Restart4;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.ForeColor = System.Drawing.Color.Black;
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            this.btnRestart.MouseEnter += new System.EventHandler(this.btnRestart_MouseEnter);
            this.btnRestart.MouseLeave += new System.EventHandler(this.Controls_MouseLeave);
            // 
            // tbType
            // 
            resources.ApplyResources(this.tbType, "tbType");
            this.tbType.BorderColor = System.Drawing.Color.White;
            this.tbType.BorderSize = 2;
            this.tbType.FocusColor = System.Drawing.Color.DodgerBlue;
            this.tbType.Name = "tbType";
            this.tbType.Radius = 15;
            this.tbType.ReadOnly = false;
            this.tbType.TabStop = false;
            this.tbType.TextChanged += new System.EventHandler(this.TypeBar_TextChanged);
            this.tbType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TypeBar_KeyDown);
            // 
            // TypingTest
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.rtbCapsLock);
            this.Controls.Add(this.sbtnMode);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.tbType);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.btnFullScreen);
            this.Controls.Add(this.tbLiveWPM);
            this.Controls.Add(this.tbTimer);
            this.Controls.Add(this.tbWordsCounter);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.sbtnTimeModes);
            this.Controls.Add(this.sbtnWordsModes);
            this.Controls.Add(this.btnTyping);
            this.ForeColor = System.Drawing.Color.White;
            this.KeyPreview = true;
            this.Name = "TypingTest";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.BackColorChanged += new System.EventHandler(this.Form1_BackColorChanged);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.tabResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbBest)).EndInit();
            this.tabResultsTable.ResumeLayout(false);
            this.tabResultsTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.tabSettings.ResumeLayout(false);
            this.tabSettings.PerformLayout();
            this.flpnlSettings.ResumeLayout(false);
            this.pnlSettings.ResumeLayout(false);
            this.pnlSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbKeyHighlightDuration)).EndInit();
            this.gbHotKeys.ResumeLayout(false);
            this.gbHotKeys.PerformLayout();
            this.tabTyping.ResumeLayout(false);
            this.pnlKeyboard.ResumeLayout(false);
            this.pnlKeyboard.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.tabProfile.ResumeLayout(false);
            this.flpnlProfile.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartWPMGroup)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbProfileTime.ResumeLayout(false);
            this.gbProfileWords.ResumeLayout(false);
            this.gbStatistics.ResumeLayout(false);
            this.gbStatistics.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartWPM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnTyping)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFullScreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.TextBox tbTimer;
        public System.Windows.Forms.TextBox tbLiveWPM;
        private System.Windows.Forms.PictureBox btnSettings;
        private System.Windows.Forms.PictureBox btnFullScreen;
        private System.Windows.Forms.RichTextBox rtbCapsLock;
        public System.Windows.Forms.TextBox tbWordsCounter;
        private System.Windows.Forms.Timer tUpdateUI;
        private System.Windows.Forms.SaveFileDialog sfdExportResultsToExcel;
        private System.Windows.Forms.Button btnClearResults;
        private System.Windows.Forms.Button btnExportResultsToExcel;
        private TabPage tabResult;
        private PictureBox pbBest;
        public RichTextBox rtbTestType;
        public RichTextBox rtbTestTypeWord;
        public RichTextBox rtbWordsWord;
        public RichTextBox rtbWordsCounter;
        public RichTextBox rtbCharactersWord;
        public RichTextBox rtbCharacters;
        public RichTextBox rtbDuration;
        public RichTextBox rtbTimeWord;
        public RichTextBox rtbAccuracyWord;
        public RichTextBox rtbAccuracy;
        public RichTextBox rtbWPMWord;
        public RichTextBox rtbFinalWPM;
        private TabPage tabResultsTable;
        private DataGridView dgvResults;
        private TabPage tabSettings;
        private Label lbWrongWordColor;
        private Label lbCorrectWordColor;
        private Label lbCurrentWordColor;
        private Label lbFormBackColor;
        private Label lbFontColor;
        private Label lbChangeSelectColor;
        private TabPage tabTyping;
        private Panel pnlKeyboard;
        public Label lbCloseBracket;
        public Label lbOpenBracket;
        public Label lbQuote;
        public Label lbSemiColon;
        public Label lbSlash;
        public Label lbPeriod;
        public Label lbComma;
        public Label lbL;
        public Label lbK;
        public Label lbJ;
        public Label lbH;
        public Label lbG;
        public Label lbF;
        public Label lbD;
        public Label lbS;
        public Label lbA;
        public Label lbSpace;
        public Label lbP;
        public Label lbO;
        public Label lbI;
        public Label lbU;
        public Label lbY;
        public Label lbT;
        public Label lbR;
        public Label lbE;
        public Label lbW;
        public Label lbQ;
        public Label lbM;
        public Label lbN;
        public Label lbB;
        public Label lbV;
        public Label lbC;
        public Label lbX;
        public Label lbZ;
        public RichTextBox rtbWords;
        private BorderlessTabControl tabs;
        public ColorButton clrbtnCounters;
        public ColorButton clrbtnTypeBarFont;
        public ColorButton clrbtnWrongWord;
        public ColorButton clrbtnCorrectWord;
        public ColorButton clrbtnCurrentWord;
        public ColorButton clrbtnBack;
        public ColorButton clrbtnFont;
        public ColorButton clrbtnMain;
        private TabPage tabProfile;
        private GroupBox gbProfileWords;
        private Label lbProfileWords100WPM;
        private Label lbProfileWords50WPM;
        private Label lbProfileWords25WPM;
        private Label lbProfileWords10WPM;
        private Label lbProfileWords100Acc;
        private Label lbProfileWords50Acc;
        private Label lbProfileWords25Acc;
        private Label lbProfileWords10Acc;
        private PictureBox btnProfile;
        private GroupBox gbProfileTime;
        private Label lbProfileTime120Acc;
        private Label lbProfileTime60Acc;
        private Label lbProfileTime30Acc;
        private Label lbProfileTime15Acc;
        private Label lbProfileTime120WPM;
        private Label lbProfileTime60WPM;
        private Label lbProfileTime30WPM;
        private Label lbProfileTime15WPM;
        private Button btnBackToProfile;
        private FlowLayoutPanel flpnlSettings;
        private Panel pnlSettings;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label7;
        private Label label6;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private FlowLayoutPanel flpnlProfile;
        private Panel panel2;
        public RichTextBox rtbRawWPM;
        public RichTextBox rtbRawWord;
        private PictureBox btnTyping;
        public ColorButton clrbtnKeyhighlight;
        private SegmentedButton sbtnMode;
        private SegmentedButton sbtnTimeModes;
        private SegmentedButton sbtnWordsModes;
        private GroupBox gbStatistics;
        private Label lbProfileAverageAccuracyLast10Tests;
        private Label lbProfileAverageAccuracy;
        private Label label22;
        private Label lbProfileAverageWPMLast10Tests;
        private Label label18;
        private Label lbProfileAverageWPM;
        private Label label17;
        private Label lbProfileTestsCompleted;
        private Label label19;
        public Button btnRepeat;
        private Label label21;
        private Label label23;
        private Label label20;
        private Panel panel3;
        private Label lbProfileTestsStarted;
        private Label label25;
        private Label label24;
        private Label lbProfileTimeTyping;
        private GroupBox groupBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartWPMGroup;
        private Label lbProfileCurrentStreak;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartWPM;
        private Label label27;
        private Label label28;
        private Label label30;
        private Label label26;
        private Label label29;
        private Label lbProfileAverageRaw;
        private LinkLabel llbShowAllHistory;
        private Label label31;
        private Label lbProfileTotalCharacters;
        private Label lbProfileTotalWords;
        private Label label34;
        private Label lbProfileAverageRawLast10Tests;
        private Panel panel6;
        private Panel panel5;
        private Panel panel7;
        private Button btnRestart;
        public RoundedTextBox tbType;
        private GroupBox gbHotKeys;
        private Label label16;
        private Label label15;
        private SegmentedButton sbtnTypeBarVisible;
        private SegmentedButton sbtnQuickRestart;
        private Label label14;
        private SegmentedButton sbtnLiveWPM;
        private Label label13;
        private Label label12;
        private SegmentedButton sbtnKeyboard;
        private Label label2;
        private ComboBox cbLanguage;
        private Label label3;
        private Button lbExportSettings;
        private Button lbResetDefaultSettings;
        private Button lbImportSettings;
        private Label label37;
        private Label label38;
        private Label label39;
        private Label label40;
        private Label label36;
        private Label label35;
        private Label label33;
        private Label label32;
        private Label label46;
        private Label label45;
        private Label label41;
        private Label label42;
        private Label label43;
        private Label label44;
        private Label lbProfilePlayingSince;
        private LinkLabel llbDevelopedBy;
        private Label label47;
        private TrackBar tkbKeyHighlightDuration;
        private Label label48;
        private Label lbKeyHighlightDurationValue;
    }
}

