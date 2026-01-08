using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using static Typing_Test.AppSettings;

namespace Typing_Test
{
    public partial class TypingTest : Form
    {
        public TypingTest()
        {
            InitializeComponent();
        }

        public AppSettings settings;

        static short NumberOfSeconds = 15;

        static short NumberOfWords = 1000;

        string[] AllLanguageWords;

        string[] CurrentWords = new string[NumberOfWords];

        public bool IsTestCompleted = false;

        int IndexOfFirstCharOfCurrentWord = 0;

        TimeSpan SecondsCounter = TimeSpan.Zero;
        Stopwatch stopwatch = new Stopwatch();

        double Diff_WPM = -1;

        Dictionary<Keys, Label> KeyboardDictionary = new Dictionary<Keys, Label>();

        ToolTip toolTip = new ToolTip();

        private string CurrentWord
        {
            get
            {
                if (Test.CurrentWordCounter >= NumberOfWords) return "";
                return CurrentWords[Test.CurrentWordCounter];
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

            if (!File.Exists(Global.LocalAppDataDbPath))
            {
                File.Copy(Global.Clean_DB_Path, Global.LocalAppDataDbPath);
            }

            Languages.GetAllLanguageNames().ForEach(L => cbLanguage.Items.Add(L));

            if (!File.Exists(Global.JsonSettingsPath))
            {
                settings = AppSettings.DefaultValues();
                using (File.Create(Global.JsonSettingsPath)) { }
                ;
                AppSettings.SaveToFile(settings);
            }

            settings = AppSettings.LoadFromFile();

            LoadSettings(settings);


            tabs.SelectTab(tabTyping);

            ChangeSomeColorsAccordingToFormBackColor();

            ResetTest();

            sbtnTimeModes.Select("15");
            sbtnMode.SelectedColor = color(settings.SelectColor);

            CustomizeToolTip();

            CheckCapsLock();

            UpdateColorButtons();
        }
    }
}
