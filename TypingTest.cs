using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Typing_Test
{
    public partial class TypingTest : Form
    {
        public TypingTest()
        {
            InitializeComponent();
        }

        public AppSettings Settings = new AppSettings();

        public TestInfo TestInfo;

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
        => Logic.NumberOfCorrectStrokes(tbType.Text, CurrentWord);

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

            Languages.GetAllLanguageNames().ForEach(L => cbLanguage.Items.Add(L));

            if (!File.Exists(Global.JsonSettingsPath))
            {
                Settings = AppSettings.DefaultValues();
                using (File.Create(Global.JsonSettingsPath)) { }
                AppSettings.SaveToFile(Settings);
            }

            Settings = AppSettings.LoadFromFile();

            TestInfo = new TestInfo(Settings.Language, Settings.Mode);

            UpdateAppSettings(Settings);

            SelectMode(Settings.Mode);

            ForceRestart = false;

            tabs.SelectTab(tabTyping);
            tbType.Focus();
        }
    }
}