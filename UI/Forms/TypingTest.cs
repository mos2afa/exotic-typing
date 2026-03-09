using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Typing_Test.Core.Services;
using static Typing_Test.AppSettingsHelper;

namespace Typing_Test
{
    public partial class TypingTest : Form
    {
        public TypingTest()
        {
            InitializeComponent();
        }

        public AppSettings Settings { get; set; } = new AppSettings();

        public TestInfo Test { get; set; }

        static short NumberOfSeconds { get; set; } = 15;

        static short NumberOfWords { get; set; } = 1000;

        List<string> AllLanguageWords { get; set; }

        List<string> CurrentWords { get; set; }

        int Index_CurrentWord { get; set; } = 0;

        int Index_FirstCharOfCurrentWord { get; set; } = 0;

        TimeSpan SecondsCounter { get; set; } = TimeSpan.Zero;
        Stopwatch stopwatch { get; set; } = new Stopwatch();

        double Diff_WPM { get; set; } = -1;

        Dictionary<Keys, Label> KeyboardDictionary { get; set; } = new Dictionary<Keys, Label>();

        ToolTip toolTip { get; set; } = new ToolTip();

        /// <summary>
        /// Used when changing important settings like language and mode
        /// </summary>
        bool ForceRestart { get; set; } = false;
        bool IsTestCompleted { get; set; } = false;

        private string CurrentWord
        {
            get
            {
                if (Index_CurrentWord >= NumberOfWords) return "";
                return CurrentWords[Index_CurrentWord];
            }
        }
        private int CorrectStrokesInCurrentWord
        => TypingTestEngineService.NumberOfCorrectStrokes(tbType.Text, CurrentWord);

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

        private void LoadApplication()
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
                Notify(StreakMessageService.GetRandomStreakMessage(), color(Settings.MainColor), 20, 5000);
            else
                Notify(WelcomeMessageService.GetRandomWelcomeMessage(), color(Settings.MainColor), 20, 5000);
        }
    }
}