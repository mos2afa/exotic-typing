
using System.Windows.Forms;

namespace Typing_Test
{
    partial class Form1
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
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tbType = new System.Windows.Forms.TextBox();
            this.btn10 = new System.Windows.Forms.Button();
            this.btn25 = new System.Windows.Forms.Button();
            this.btn50 = new System.Windows.Forms.Button();
            this.btn100 = new System.Windows.Forms.Button();
            this.btn15 = new System.Windows.Forms.Button();
            this.btn30 = new System.Windows.Forms.Button();
            this.btn60 = new System.Windows.Forms.Button();
            this.btn120 = new System.Windows.Forms.Button();
            this.tbTimer = new System.Windows.Forms.TextBox();
            this.btnTime = new System.Windows.Forms.Button();
            this.btnWords = new System.Windows.Forms.Button();
            this.tbLiveWPM = new System.Windows.Forms.TextBox();
            this.cdChangeColor = new System.Windows.Forms.ColorDialog();
            this.rtbCapsLock = new System.Windows.Forms.RichTextBox();
            this.tbWordsCounter = new System.Windows.Forms.TextBox();
            this.lbExportResultsToExcel = new System.Windows.Forms.Label();
            this.lbClearResults = new System.Windows.Forms.Label();
            this.lbHideResults = new System.Windows.Forms.Label();
            this.tUpdateUI = new System.Windows.Forms.Timer(this.components);
            this.sfdExportResultsToExcel = new System.Windows.Forms.SaveFileDialog();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.PictureBox();
            this.tabResult = new System.Windows.Forms.TabPage();
            this.pbBest = new System.Windows.Forms.PictureBox();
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
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.lbShowResults = new System.Windows.Forms.Label();
            this.lbChangeCountersColor = new System.Windows.Forms.Label();
            this.lbTypeBarForeColor = new System.Windows.Forms.Label();
            this.cbLanguage = new System.Windows.Forms.ComboBox();
            this.lbResetDefaultSettings = new System.Windows.Forms.Label();
            this.lbImportSettings = new System.Windows.Forms.Label();
            this.lbWrongWordColor = new System.Windows.Forms.Label();
            this.lbExportSettings = new System.Windows.Forms.Label();
            this.lbCorrectWordColor = new System.Windows.Forms.Label();
            this.lbCurrentWordColor = new System.Windows.Forms.Label();
            this.lbFormBackColor = new System.Windows.Forms.Label();
            this.lbFontColor = new System.Windows.Forms.Label();
            this.lbChangeSelectColor = new System.Windows.Forms.Label();
            this.tabTyping = new System.Windows.Forms.TabPage();
            this.pnlKeyboard = new System.Windows.Forms.Panel();
            this.lbCloseBracket = new System.Windows.Forms.Label();
            this.lbOpenBracket = new System.Windows.Forms.Label();
            this.lbQuote = new System.Windows.Forms.Label();
            this.lbSemiColon = new System.Windows.Forms.Label();
            this.lbSlash = new System.Windows.Forms.Label();
            this.lbPeriod = new System.Windows.Forms.Label();
            this.lbComma = new System.Windows.Forms.Label();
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
            this.lbM = new System.Windows.Forms.Label();
            this.lbN = new System.Windows.Forms.Label();
            this.lbB = new System.Windows.Forms.Label();
            this.lbV = new System.Windows.Forms.Label();
            this.lbC = new System.Windows.Forms.Label();
            this.lbX = new System.Windows.Forms.Label();
            this.lbZ = new System.Windows.Forms.Label();
            this.rtbWords = new System.Windows.Forms.RichTextBox();
            this.tabControl = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).BeginInit();
            this.tabResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbBest)).BeginInit();
            this.tabResultsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.tabSettings.SuspendLayout();
            this.tabTyping.SuspendLayout();
            this.pnlKeyboard.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbType
            // 
            resources.ApplyResources(this.tbType, "tbType");
            this.tbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(24)))));
            this.tbType.ForeColor = System.Drawing.Color.White;
            this.tbType.Name = "tbType";
            this.tbType.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.tbType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbType_KeyDown);
            // 
            // btn10
            // 
            resources.ApplyResources(this.btn10, "btn10");
            this.btn10.BackColor = System.Drawing.Color.Black;
            this.btn10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn10.Name = "btn10";
            this.btn10.TabStop = false;
            this.btn10.UseVisualStyleBackColor = false;
            this.btn10.Click += new System.EventHandler(this.btnChangeNumberOfWords_Click);
            // 
            // btn25
            // 
            resources.ApplyResources(this.btn25, "btn25");
            this.btn25.BackColor = System.Drawing.Color.Black;
            this.btn25.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn25.Name = "btn25";
            this.btn25.TabStop = false;
            this.btn25.UseVisualStyleBackColor = false;
            this.btn25.Click += new System.EventHandler(this.btnChangeNumberOfWords_Click);
            // 
            // btn50
            // 
            resources.ApplyResources(this.btn50, "btn50");
            this.btn50.BackColor = System.Drawing.Color.Black;
            this.btn50.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn50.Name = "btn50";
            this.btn50.TabStop = false;
            this.btn50.UseVisualStyleBackColor = false;
            this.btn50.Click += new System.EventHandler(this.btnChangeNumberOfWords_Click);
            // 
            // btn100
            // 
            resources.ApplyResources(this.btn100, "btn100");
            this.btn100.BackColor = System.Drawing.Color.Black;
            this.btn100.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn100.Name = "btn100";
            this.btn100.TabStop = false;
            this.btn100.UseVisualStyleBackColor = false;
            this.btn100.Click += new System.EventHandler(this.btnChangeNumberOfWords_Click);
            // 
            // btn15
            // 
            resources.ApplyResources(this.btn15, "btn15");
            this.btn15.BackColor = System.Drawing.Color.Black;
            this.btn15.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn15.ForeColor = System.Drawing.Color.White;
            this.btn15.Name = "btn15";
            this.btn15.TabStop = false;
            this.btn15.UseVisualStyleBackColor = false;
            this.btn15.Click += new System.EventHandler(this.btnChangeNumberOfSeconds_Click);
            // 
            // btn30
            // 
            resources.ApplyResources(this.btn30, "btn30");
            this.btn30.BackColor = System.Drawing.Color.Black;
            this.btn30.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn30.ForeColor = System.Drawing.Color.White;
            this.btn30.Name = "btn30";
            this.btn30.TabStop = false;
            this.btn30.UseVisualStyleBackColor = false;
            this.btn30.Click += new System.EventHandler(this.btnChangeNumberOfSeconds_Click);
            // 
            // btn60
            // 
            resources.ApplyResources(this.btn60, "btn60");
            this.btn60.BackColor = System.Drawing.Color.Black;
            this.btn60.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn60.ForeColor = System.Drawing.Color.White;
            this.btn60.Name = "btn60";
            this.btn60.TabStop = false;
            this.btn60.UseVisualStyleBackColor = false;
            this.btn60.Click += new System.EventHandler(this.btnChangeNumberOfSeconds_Click);
            // 
            // btn120
            // 
            resources.ApplyResources(this.btn120, "btn120");
            this.btn120.BackColor = System.Drawing.Color.Black;
            this.btn120.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn120.ForeColor = System.Drawing.Color.White;
            this.btn120.Name = "btn120";
            this.btn120.TabStop = false;
            this.btn120.UseVisualStyleBackColor = false;
            this.btn120.Click += new System.EventHandler(this.btnChangeNumberOfSeconds_Click);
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
            // btnTime
            // 
            resources.ApplyResources(this.btnTime, "btnTime");
            this.btnTime.BackColor = System.Drawing.Color.Black;
            this.btnTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTime.ForeColor = System.Drawing.Color.White;
            this.btnTime.Name = "btnTime";
            this.btnTime.TabStop = false;
            this.btnTime.UseVisualStyleBackColor = false;
            this.btnTime.Click += new System.EventHandler(this.btnTime_Click);
            // 
            // btnWords
            // 
            resources.ApplyResources(this.btnWords, "btnWords");
            this.btnWords.BackColor = System.Drawing.Color.Black;
            this.btnWords.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWords.ForeColor = System.Drawing.Color.White;
            this.btnWords.Name = "btnWords";
            this.btnWords.TabStop = false;
            this.btnWords.UseVisualStyleBackColor = false;
            this.btnWords.Click += new System.EventHandler(this.btnWords_Click);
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
            this.tbLiveWPM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // cdChangeColor
            // 
            this.cdChangeColor.FullOpen = true;
            // 
            // rtbCapsLock
            // 
            resources.ApplyResources(this.rtbCapsLock, "rtbCapsLock");
            this.rtbCapsLock.BackColor = System.Drawing.Color.DeepPink;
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
            // lbExportResultsToExcel
            // 
            resources.ApplyResources(this.lbExportResultsToExcel, "lbExportResultsToExcel");
            this.lbExportResultsToExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbExportResultsToExcel.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbExportResultsToExcel.Name = "lbExportResultsToExcel";
            this.lbExportResultsToExcel.Click += new System.EventHandler(this.lbExportResultsToExcel_Click);
            // 
            // lbClearResults
            // 
            resources.ApplyResources(this.lbClearResults, "lbClearResults");
            this.lbClearResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbClearResults.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbClearResults.Name = "lbClearResults";
            this.lbClearResults.Click += new System.EventHandler(this.lbClearResults_Click_1);
            // 
            // lbHideResults
            // 
            resources.ApplyResources(this.lbHideResults, "lbHideResults");
            this.lbHideResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbHideResults.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbHideResults.Name = "lbHideResults";
            this.lbHideResults.Click += new System.EventHandler(this.lbHideResults_Click);
            // 
            // tUpdateUI
            // 
            this.tUpdateUI.Interval = 1000;
            this.tUpdateUI.Tick += new System.EventHandler(this.tUpdateUI_Tick);
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = global::Typing_Test.Properties.Resources.fullscreen;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // btnRestart
            // 
            resources.ApplyResources(this.btnRestart, "btnRestart");
            this.btnRestart.BackColor = System.Drawing.Color.Black;
            this.btnRestart.BackgroundImage = global::Typing_Test.Properties.Resources.Restart2;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.ForeColor = System.Drawing.Color.Black;
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.Image = global::Typing_Test.Properties.Resources.setting;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.TabStop = false;
            this.btnSettings.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // tabResult
            // 
            this.tabResult.BackColor = System.Drawing.Color.Black;
            this.tabResult.Controls.Add(this.pbBest);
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
            // pbBest
            // 
            this.pbBest.BackColor = System.Drawing.Color.Black;
            this.pbBest.Cursor = System.Windows.Forms.Cursors.Default;
            this.pbBest.Image = global::Typing_Test.Properties.Resources.blackStar;
            resources.ApplyResources(this.pbBest, "pbBest");
            this.pbBest.Name = "pbBest";
            this.pbBest.TabStop = false;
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
            // 
            // tabResultsTable
            // 
            this.tabResultsTable.Controls.Add(this.dgvResults);
            this.tabResultsTable.Controls.Add(this.lbClearResults);
            this.tabResultsTable.Controls.Add(this.lbHideResults);
            this.tabResultsTable.Controls.Add(this.lbExportResultsToExcel);
            resources.ApplyResources(this.tabResultsTable, "tabResultsTable");
            this.tabResultsTable.Name = "tabResultsTable";
            this.tabResultsTable.UseVisualStyleBackColor = true;
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToOrderColumns = true;
            this.dgvResults.BackgroundColor = System.Drawing.Color.Black;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.GridColor = System.Drawing.Color.Blue;
            resources.ApplyResources(this.dgvResults, "dgvResults");
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowTemplate.Height = 24;
            this.dgvResults.TabStop = false;
            // 
            // tabSettings
            // 
            this.tabSettings.BackColor = System.Drawing.Color.Black;
            this.tabSettings.Controls.Add(this.lbShowResults);
            this.tabSettings.Controls.Add(this.lbChangeCountersColor);
            this.tabSettings.Controls.Add(this.lbTypeBarForeColor);
            this.tabSettings.Controls.Add(this.cbLanguage);
            this.tabSettings.Controls.Add(this.lbResetDefaultSettings);
            this.tabSettings.Controls.Add(this.lbImportSettings);
            this.tabSettings.Controls.Add(this.lbWrongWordColor);
            this.tabSettings.Controls.Add(this.lbExportSettings);
            this.tabSettings.Controls.Add(this.lbCorrectWordColor);
            this.tabSettings.Controls.Add(this.lbCurrentWordColor);
            this.tabSettings.Controls.Add(this.lbFormBackColor);
            this.tabSettings.Controls.Add(this.lbFontColor);
            this.tabSettings.Controls.Add(this.lbChangeSelectColor);
            resources.ApplyResources(this.tabSettings, "tabSettings");
            this.tabSettings.Name = "tabSettings";
            // 
            // lbShowResults
            // 
            resources.ApplyResources(this.lbShowResults, "lbShowResults");
            this.lbShowResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbShowResults.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbShowResults.Name = "lbShowResults";
            // 
            // lbChangeCountersColor
            // 
            resources.ApplyResources(this.lbChangeCountersColor, "lbChangeCountersColor");
            this.lbChangeCountersColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbChangeCountersColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbChangeCountersColor.Name = "lbChangeCountersColor";
            this.lbChangeCountersColor.Click += new System.EventHandler(this.lbChangeCountersColor_Click);
            // 
            // lbTypeBarForeColor
            // 
            resources.ApplyResources(this.lbTypeBarForeColor, "lbTypeBarForeColor");
            this.lbTypeBarForeColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbTypeBarForeColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbTypeBarForeColor.Name = "lbTypeBarForeColor";
            this.lbTypeBarForeColor.Click += new System.EventHandler(this.lbTypeBarForeColor_Click);
            // 
            // cbLanguage
            // 
            this.cbLanguage.BackColor = System.Drawing.Color.Black;
            this.cbLanguage.DisplayMember = "0";
            this.cbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbLanguage, "cbLanguage");
            this.cbLanguage.ForeColor = System.Drawing.Color.DodgerBlue;
            this.cbLanguage.FormattingEnabled = true;
            this.cbLanguage.Name = "cbLanguage";
            this.cbLanguage.TabStop = false;
            this.cbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbLanguage_SelectedIndexChanged);
            // 
            // lbResetDefaultSettings
            // 
            resources.ApplyResources(this.lbResetDefaultSettings, "lbResetDefaultSettings");
            this.lbResetDefaultSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbResetDefaultSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbResetDefaultSettings.Name = "lbResetDefaultSettings";
            // 
            // lbImportSettings
            // 
            resources.ApplyResources(this.lbImportSettings, "lbImportSettings");
            this.lbImportSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbImportSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbImportSettings.Name = "lbImportSettings";
            // 
            // lbWrongWordColor
            // 
            resources.ApplyResources(this.lbWrongWordColor, "lbWrongWordColor");
            this.lbWrongWordColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbWrongWordColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbWrongWordColor.Name = "lbWrongWordColor";
            this.lbWrongWordColor.Click += new System.EventHandler(this.lbWrongWordColor_Click);
            // 
            // lbExportSettings
            // 
            resources.ApplyResources(this.lbExportSettings, "lbExportSettings");
            this.lbExportSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbExportSettings.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbExportSettings.Name = "lbExportSettings";
            // 
            // lbCorrectWordColor
            // 
            resources.ApplyResources(this.lbCorrectWordColor, "lbCorrectWordColor");
            this.lbCorrectWordColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbCorrectWordColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbCorrectWordColor.Name = "lbCorrectWordColor";
            this.lbCorrectWordColor.Click += new System.EventHandler(this.lbCorrectWordColor_Click);
            // 
            // lbCurrentWordColor
            // 
            resources.ApplyResources(this.lbCurrentWordColor, "lbCurrentWordColor");
            this.lbCurrentWordColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbCurrentWordColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbCurrentWordColor.Name = "lbCurrentWordColor";
            this.lbCurrentWordColor.Click += new System.EventHandler(this.lbCurrentWordColor_Click);
            // 
            // lbFormBackColor
            // 
            resources.ApplyResources(this.lbFormBackColor, "lbFormBackColor");
            this.lbFormBackColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbFormBackColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbFormBackColor.Name = "lbFormBackColor";
            this.lbFormBackColor.Click += new System.EventHandler(this.lbChangeFormBackColor_Click);
            // 
            // lbFontColor
            // 
            resources.ApplyResources(this.lbFontColor, "lbFontColor");
            this.lbFontColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbFontColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbFontColor.Name = "lbFontColor";
            this.lbFontColor.Click += new System.EventHandler(this.lbFontColor_Click);
            // 
            // lbChangeSelectColor
            // 
            resources.ApplyResources(this.lbChangeSelectColor, "lbChangeSelectColor");
            this.lbChangeSelectColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbChangeSelectColor.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbChangeSelectColor.Name = "lbChangeSelectColor";
            this.lbChangeSelectColor.Click += new System.EventHandler(this.lbChangeSelectColor_Click);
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
            this.pnlKeyboard.Controls.Add(this.lbCloseBracket);
            this.pnlKeyboard.Controls.Add(this.lbOpenBracket);
            this.pnlKeyboard.Controls.Add(this.lbQuote);
            this.pnlKeyboard.Controls.Add(this.lbSemiColon);
            this.pnlKeyboard.Controls.Add(this.lbSlash);
            this.pnlKeyboard.Controls.Add(this.lbPeriod);
            this.pnlKeyboard.Controls.Add(this.lbComma);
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
            this.pnlKeyboard.Controls.Add(this.lbM);
            this.pnlKeyboard.Controls.Add(this.lbN);
            this.pnlKeyboard.Controls.Add(this.lbB);
            this.pnlKeyboard.Controls.Add(this.lbV);
            this.pnlKeyboard.Controls.Add(this.lbC);
            this.pnlKeyboard.Controls.Add(this.lbX);
            this.pnlKeyboard.Controls.Add(this.lbZ);
            this.pnlKeyboard.Name = "pnlKeyboard";
            // 
            // lbCloseBracket
            // 
            this.lbCloseBracket.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbCloseBracket, "lbCloseBracket");
            this.lbCloseBracket.ForeColor = System.Drawing.Color.White;
            this.lbCloseBracket.Name = "lbCloseBracket";
            // 
            // lbOpenBracket
            // 
            this.lbOpenBracket.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbOpenBracket, "lbOpenBracket");
            this.lbOpenBracket.ForeColor = System.Drawing.Color.White;
            this.lbOpenBracket.Name = "lbOpenBracket";
            // 
            // lbQuote
            // 
            this.lbQuote.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbQuote, "lbQuote");
            this.lbQuote.ForeColor = System.Drawing.Color.White;
            this.lbQuote.Name = "lbQuote";
            // 
            // lbSemiColon
            // 
            this.lbSemiColon.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbSemiColon, "lbSemiColon");
            this.lbSemiColon.ForeColor = System.Drawing.Color.White;
            this.lbSemiColon.Name = "lbSemiColon";
            // 
            // lbSlash
            // 
            this.lbSlash.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbSlash, "lbSlash");
            this.lbSlash.ForeColor = System.Drawing.Color.White;
            this.lbSlash.Name = "lbSlash";
            // 
            // lbPeriod
            // 
            this.lbPeriod.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbPeriod, "lbPeriod");
            this.lbPeriod.ForeColor = System.Drawing.Color.White;
            this.lbPeriod.Name = "lbPeriod";
            // 
            // lbComma
            // 
            this.lbComma.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbComma, "lbComma");
            this.lbComma.ForeColor = System.Drawing.Color.White;
            this.lbComma.Name = "lbComma";
            // 
            // lbL
            // 
            this.lbL.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbL, "lbL");
            this.lbL.ForeColor = System.Drawing.Color.White;
            this.lbL.Name = "lbL";
            // 
            // lbK
            // 
            this.lbK.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbK, "lbK");
            this.lbK.ForeColor = System.Drawing.Color.White;
            this.lbK.Name = "lbK";
            // 
            // lbJ
            // 
            this.lbJ.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbJ, "lbJ");
            this.lbJ.ForeColor = System.Drawing.Color.White;
            this.lbJ.Name = "lbJ";
            // 
            // lbH
            // 
            this.lbH.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbH, "lbH");
            this.lbH.ForeColor = System.Drawing.Color.White;
            this.lbH.Name = "lbH";
            // 
            // lbG
            // 
            this.lbG.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbG, "lbG");
            this.lbG.ForeColor = System.Drawing.Color.White;
            this.lbG.Name = "lbG";
            // 
            // lbF
            // 
            this.lbF.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbF, "lbF");
            this.lbF.ForeColor = System.Drawing.Color.White;
            this.lbF.Name = "lbF";
            // 
            // lbD
            // 
            this.lbD.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbD, "lbD");
            this.lbD.ForeColor = System.Drawing.Color.White;
            this.lbD.Name = "lbD";
            // 
            // lbS
            // 
            this.lbS.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbS, "lbS");
            this.lbS.ForeColor = System.Drawing.Color.White;
            this.lbS.Name = "lbS";
            // 
            // lbA
            // 
            this.lbA.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbA, "lbA");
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
            // lbP
            // 
            this.lbP.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbP, "lbP");
            this.lbP.ForeColor = System.Drawing.Color.White;
            this.lbP.Name = "lbP";
            // 
            // lbO
            // 
            this.lbO.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbO, "lbO");
            this.lbO.ForeColor = System.Drawing.Color.White;
            this.lbO.Name = "lbO";
            // 
            // lbI
            // 
            this.lbI.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbI, "lbI");
            this.lbI.ForeColor = System.Drawing.Color.White;
            this.lbI.Name = "lbI";
            // 
            // lbU
            // 
            this.lbU.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbU, "lbU");
            this.lbU.ForeColor = System.Drawing.Color.White;
            this.lbU.Name = "lbU";
            // 
            // lbY
            // 
            this.lbY.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbY, "lbY");
            this.lbY.ForeColor = System.Drawing.Color.White;
            this.lbY.Name = "lbY";
            // 
            // lbT
            // 
            this.lbT.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbT, "lbT");
            this.lbT.ForeColor = System.Drawing.Color.White;
            this.lbT.Name = "lbT";
            // 
            // lbR
            // 
            this.lbR.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbR, "lbR");
            this.lbR.ForeColor = System.Drawing.Color.White;
            this.lbR.Name = "lbR";
            // 
            // lbE
            // 
            this.lbE.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbE, "lbE");
            this.lbE.ForeColor = System.Drawing.Color.White;
            this.lbE.Name = "lbE";
            // 
            // lbW
            // 
            this.lbW.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbW, "lbW");
            this.lbW.ForeColor = System.Drawing.Color.White;
            this.lbW.Name = "lbW";
            // 
            // lbQ
            // 
            this.lbQ.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbQ, "lbQ");
            this.lbQ.ForeColor = System.Drawing.Color.White;
            this.lbQ.Name = "lbQ";
            // 
            // lbM
            // 
            this.lbM.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbM, "lbM");
            this.lbM.ForeColor = System.Drawing.Color.White;
            this.lbM.Name = "lbM";
            // 
            // lbN
            // 
            this.lbN.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbN, "lbN");
            this.lbN.ForeColor = System.Drawing.Color.White;
            this.lbN.Name = "lbN";
            // 
            // lbB
            // 
            this.lbB.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbB, "lbB");
            this.lbB.ForeColor = System.Drawing.Color.White;
            this.lbB.Name = "lbB";
            // 
            // lbV
            // 
            this.lbV.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbV, "lbV");
            this.lbV.ForeColor = System.Drawing.Color.White;
            this.lbV.Name = "lbV";
            // 
            // lbC
            // 
            this.lbC.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbC, "lbC");
            this.lbC.ForeColor = System.Drawing.Color.White;
            this.lbC.Name = "lbC";
            // 
            // lbX
            // 
            this.lbX.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbX, "lbX");
            this.lbX.ForeColor = System.Drawing.Color.White;
            this.lbX.Name = "lbX";
            // 
            // lbZ
            // 
            this.lbZ.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lbZ, "lbZ");
            this.lbZ.ForeColor = System.Drawing.Color.White;
            this.lbZ.Name = "lbZ";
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
            this.rtbWords.VisibleChanged += new System.EventHandler(this.rtbWords_VisibleChanged);
            this.rtbWords.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PerformMouseDown);
            // 
            // tabControl
            // 
            resources.ApplyResources(this.tabControl, "tabControl");
            this.tabControl.Controls.Add(this.tabTyping);
            this.tabControl.Controls.Add(this.tabSettings);
            this.tabControl.Controls.Add(this.tabResultsTable);
            this.tabControl.Controls.Add(this.tabResult);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btn120);
            this.Controls.Add(this.btn60);
            this.Controls.Add(this.btn30);
            this.Controls.Add(this.btn15);
            this.Controls.Add(this.btn100);
            this.Controls.Add(this.btn50);
            this.Controls.Add(this.btn25);
            this.Controls.Add(this.btn10);
            this.Controls.Add(this.rtbCapsLock);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnWords);
            this.Controls.Add(this.btnTime);
            this.Controls.Add(this.tbType);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.tbLiveWPM);
            this.Controls.Add(this.tbTimer);
            this.Controls.Add(this.tbWordsCounter);
            this.Controls.Add(this.btnSettings);
            this.ForeColor = System.Drawing.Color.White;
            this.KeyPreview = true;
            this.Name = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.BackColorChanged += new System.EventHandler(this.Form1_BackColorChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown_1);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).EndInit();
            this.tabResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbBest)).EndInit();
            this.tabResultsTable.ResumeLayout(false);
            this.tabResultsTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.tabSettings.ResumeLayout(false);
            this.tabSettings.PerformLayout();
            this.tabTyping.ResumeLayout(false);
            this.pnlKeyboard.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Button btnRestart;
        public System.Windows.Forms.TextBox tbType;
        public System.Windows.Forms.Button btn10;
        public System.Windows.Forms.Button btn25;
        public System.Windows.Forms.Button btn50;
        public System.Windows.Forms.Button btn100;
        public System.Windows.Forms.Button btn15;
        public System.Windows.Forms.Button btn30;
        public System.Windows.Forms.Button btn60;
        public System.Windows.Forms.Button btn120;
        public System.Windows.Forms.TextBox tbTimer;
        public System.Windows.Forms.Button btnTime;
        public System.Windows.Forms.Button btnWords;
        public System.Windows.Forms.TextBox tbLiveWPM;
        private System.Windows.Forms.ColorDialog cdChangeColor;
        private System.Windows.Forms.PictureBox btnSettings;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.RichTextBox rtbCapsLock;
        public System.Windows.Forms.TextBox tbWordsCounter;
        private System.Windows.Forms.Timer tUpdateUI;
        private System.Windows.Forms.SaveFileDialog sfdExportResultsToExcel;
        private System.Windows.Forms.Label lbClearResults;
        private System.Windows.Forms.Label lbExportResultsToExcel;
        private System.Windows.Forms.Label lbHideResults;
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
        private Label lbShowResults;
        private Label lbChangeCountersColor;
        private Label lbTypeBarForeColor;
        private ComboBox cbLanguage;
        private Label lbResetDefaultSettings;
        private Label lbImportSettings;
        private Label lbWrongWordColor;
        private Label lbExportSettings;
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
        private TabControl tabControl;
    }
}

