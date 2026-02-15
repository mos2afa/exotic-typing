using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Typing_Test.UI.Custom_Controls;
using static Typing_Test.AppSettingsHelper;

namespace Typing_Test
{
    public partial class TypingTest : Form
    {
        public TypingTest()
        {
            InitializeComponent();
        }

        public AppSettings Settings = new AppSettings();

        public TestInfo Test;

        static short NumberOfSeconds = 15;

        static short NumberOfWords = 1000;

        string[] AllLanguageWords;

        string[] CurrentWords = new string[NumberOfWords];

        bool IsTestCompleted = false;

        int Index_CurrentWord = 0;

        int Index_FirstCharOfCurrentWord = 0;

        TimeSpan SecondsCounter = TimeSpan.Zero;
        Stopwatch stopwatch = new Stopwatch();

        double Diff_WPM = -1;

        Dictionary<Keys, Label> KeyboardDictionary = new Dictionary<Keys, Label>();

        ToolTip toolTip = new ToolTip();

        /// <summary>
        /// Used when changing important settings like language and mode
        /// </summary>
        bool ForceRestart { get; set; }

        private string CurrentWord
        {
            get
            {
                if (Index_CurrentWord >= NumberOfWords) return "";
                return CurrentWords[Index_CurrentWord];
            }
        }
        private int CorrectStrokesInCurrentWord
        => TypingTestEngine.NumberOfCorrectStrokes(tbType.Text, CurrentWord);

        Keys NextKey
        {
            get
            {
                if (AreAllWordsTyped()) return Keys.None;

                if (tbType.Text.Length >= CurrentWord.Length)
                    return Keys.Space;

                return (Keys)char.ToUpper(CurrentWord[tbType.Text.Length]);
            }
        }
        Keys CurrentKey
        {
            get; set;
        } = Keys.None;

        private void LoadFirstTime()
        {
            InitializeKeyboardDictionary();

            CustomizeToolTip();

            CheckCapsLock();

            if (!File.Exists(Global.LocalAppDataDbPath))
                File.Copy(Global.Clean_DB_Path, Global.LocalAppDataDbPath);

            LanguageRepository.GetAllLanguageNames().ForEach(L => cbLanguage.Items.Add(L));

            if (!File.Exists(Global.JsonSettingsPath))
            {
                Settings = AppSettings.DefaultValues();
                using (File.Create(Global.JsonSettingsPath)) { }
                AppSettingsHelper.SaveToFile(Settings);
            }

            Settings = AppSettingsHelper.LoadFromFile();

            Test = new TestInfo(Settings.Language, Settings.Mode);

            UpdateAppSettings(Settings);

            SelectMode(Settings.Mode);

            ForceRestart = false;

            if (!TestRepository.ClaimedTodayStreak())
                Notify("Play today to keep your streak going!", color(Settings.MainColor), 20, 5000);
            else
                Notify("Welcome back!", color(Settings.MainColor), 20, 5000);

            tabs.SelectTab(tabTyping);
            tbType.Focus();
        }
    }
}