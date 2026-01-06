using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Button = System.Windows.Forms.Button;
using static Typing_Test.AppSettings;

namespace Typing_Test
{
    public partial class TypingTest
    {
        static short NumberOfSeconds = 15;

        static short NumberOfWords = 1000;

        string[] AllLanguageWords;

        string[] CurrentWords = new string[NumberOfWords];

        public bool IsTestCompleted = false;

        Keys NextKey
        {
            get
            {
                if(AreAllWordsTyped()) return Keys.None;

                if (tbType.Text.Length >= CurrentWord.Length)
                    return Keys.Space;

                return (Keys)char.ToUpper(CurrentWord[tbType.Text.Length]);
            }
        }

        Keys CurrentKey
        {
            get; set;
        } = Keys.None;

        private bool IsCurrentWordTypedCorrectly()
        {
            return tbType.Text == CurrentWord;
        }


        private void RestartWords()
        {
            rtbWords.SelectAll();
            rtbWords.SelectionColor = DefaultBackColor;

            CurrentWords = Logic.FillRandomWords(AllLanguageWords,NumberOfWords);
            rtbWords.Text = Logic.ConvertStringArrayToString(CurrentWords);

            tbType.Text = "";
            tbType.Focus();

            Test.CurrentWordCounter = 0;
            Test.CorrectWords = 0;
            Test.WrongWords = 0;
            Test.CorrectStrokes = 0;
            Test.WrongStrokes = 0;

            SetFirstWordColor();

            rtbWords.Select(0, 1);
            rtbWords.ScrollToCaret();
        }

        public void SetFirstWordColor()
        {
            IndexOfFirstCharOfCurrentWord = 0;
            rtbWords.Select(IndexOfFirstCharOfCurrentWord, CurrentWords[0].Length);
            rtbWords.SelectionColor = color(settings.CurrentWordColor);
        }

        private void ResetTest()
        {
            if (tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult)
            {
                RestartWords();
                ResetCounters();

                tbType.ReadOnly = false;

                if (settings.Keyboard == Keyboard.Next)
                    HighLightNextCharacter();
                else
                    ResetKeyboard();
            }
        }

        private void ResetKeyboard()
        {
            foreach (Label label in pnlKeyboard.Controls)
                label.BackColor = this.BackColor;
        }

        private bool AreAllWordsTyped()
        {
            return Test.CurrentWordCounter >= NumberOfWords;
        }

        private bool IsWordTypingFinished()
        {
            return tbType.Text.EndsWith(" ");
        }

        private void CheckEachCharInCurrentWord()
        {
            if (AreAllWordsTyped()) return;

            rtbWords.Select(IndexOfFirstCharOfCurrentWord, CurrentWords[Test.CurrentWordCounter].Length);

            if (Logic.CheckEachChar(tbType.Text, CurrentWord))
            {
                rtbWords.SelectionBackColor = rtbWords.BackColor;
            }
            else
            {
                rtbWords.SelectionBackColor = color(settings.WrongWordColor);
            }
        }



        private void tbTypeTextChanged()
        {
            if(settings.Keyboard == Keyboard.Next)
            {
                HighLightNextCharacter();
            }

            if (tbType.Text.Trim() == "")
            {
                rtbWords.SelectionBackColor = rtbWords.BackColor;
                tbType.Text = "";
                return;
            }

            StartTest();

            CheckEachCharInCurrentWord();

            if (IsWordTypingFinished())
            {
                tbType.Text = tbType.Text.Trim();

                bool TypedCorrectly = IsCurrentWordTypedCorrectly(); 

                if(TypedCorrectly)
                {
                    Test.CorrectWords++;
                    Test.CorrectStrokes += CurrentWord.Length + 1;

                    SetPrevWordColor(color(settings.CorrectWordColor));
                }
                else
                {
                    Test.WrongWords++;
                    Test.WrongStrokes += CurrentWord.Length;

                    SetPrevWordColor(color(settings.WrongWordColor));
                }

                rtbWords.SelectionBackColor = rtbWords.BackColor;

                UpdateIndexOfFirstCharOfCurrentWord();

                Test.CurrentWordCounter++;
                tbWordsCounter.Text =  $"{Test.CurrentWordCounter}/{NumberOfWords}";

                SetCurrentWordColor();

                rtbWords.ScrollToCaret();

                tbType.Text = "";

                if (AreAllWordsTyped())
                {
                    IsTestCompleted = true;
                    tbType.ReadOnly = true;
                    ShowResults();
                    ResetCounters();
                }
            }
        }

        int IndexOfFirstCharOfCurrentWord = 0;

        private void SetPrevWordColor(Color color)
        {
            rtbWords.Select(IndexOfFirstCharOfCurrentWord, CurrentWord.Length);

            rtbWords.SelectionColor = color;
        }

        private void UpdateIndexOfFirstCharOfCurrentWord()
        {
            IndexOfFirstCharOfCurrentWord += 1 + CurrentWords[Test.CurrentWordCounter].Length;
        }

        private void SetCurrentWordColor()
        {
            if (!AreAllWordsTyped())
            {
                rtbWords.Select(IndexOfFirstCharOfCurrentWord, CurrentWords[Test.CurrentWordCounter].Length);
                rtbWords.SelectionColor = color(settings.CurrentWordColor);
            }
        }        

        private void ChangeCurrentLanguage(string Name)
        {
            string SelectedLanguage = Languages.GetLanguageWords(Name);
            AllLanguageWords = SelectedLanguage.Split(' ');
            RestartWords();
        }

        TimeSpan SecondsCounter = TimeSpan.Zero;
        Stopwatch stopwatch = new Stopwatch();
        private string CurrentWord
        {
            get
            {
                if (Test.CurrentWordCounter >= NumberOfWords) return "";
                return CurrentWords[Test.CurrentWordCounter];
            }
        }

        private int CorrectStrokesInCurrentWord
        {
            get { return Logic.NumberOfCorrectStrokes(tbType.Text, CurrentWord); }
        }


        private double CalcWPMForCurrentTest(bool raw = false)
        {
            double ElapsedMilliseconds = 0.00;

            if(Test.IsTimeMode())
                ElapsedMilliseconds = SecondsCounter.TotalSeconds*1000;
            else
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;

            if(!raw)
                return Logic.CalcWPM(Test.CorrectStrokes + CorrectStrokesInCurrentWord, ElapsedMilliseconds);
            else
                return Logic.CalcWPM(Test.CorrectStrokes + Test.WrongStrokes + tbType.Text.Length, ElapsedMilliseconds);
        }

        private double CalcAccuracyForCurrentTest()
        {
            if (Test.CurrentWordCounter == 0)
                return 0.0;
            else
                return Logic.CalcAccuracy(Test.CorrectStrokes, Test.WrongStrokes);
        }



        double Diff_WPM = -1;

        private void ShowResults()
        {
            tabs.SelectTab(tabResult);

            Test.Language = cbLanguage.SelectedItem.ToString();
            Test.WPM = Math.Round(CalcWPMForCurrentTest(),2);
            Test.Accuracy = Math.Round(CalcAccuracyForCurrentTest(),2);
            Test.DurationSeconds = Math.Round(Test.IsTimeMode()? SecondsCounter.TotalSeconds :stopwatch.Elapsed.TotalSeconds,2);
            Test.RawWPM = Math.Round(CalcWPMForCurrentTest(true), 2);

            rtbTestType.Text = $"{Test.Mode}\n{Test.Language}";
            rtbAccuracy.Text = Test.Accuracy.ToString("F0") + "%";
            rtbFinalWPM.Text = Convert.ToInt16(Test.WPM).ToString();
            rtbDuration.Text = Test.DurationSeconds.ToString("F0") +"s";
            rtbWordsCounter.Text = $"{Test .CorrectWords}/{Test.WrongWords}";
            rtbCharacters.Text = $"{Test.CorrectStrokes}/{Test.WrongStrokes}";
            rtbRawWPM.Text = Convert.ToInt16(Test.RawWPM).ToString();

            Diff_WPM = Test.WPM - Test.GetMaxWPM(Test.Language,Test.Mode);

            if (Diff_WPM >0)
                pbBest.Show();
            else
                pbBest.Hide();

            Test.TestDate = DateTime.Now;

            Test.AddResult();

            tbType.Focus();
        }

        private void CanType()
        {
            tbType.ReadOnly = !rtbWords.Visible;
        }

        private void ChangeNumberOfSeconds(short selected_btn)
        {
            Test.Mode = (enMode)selected_btn;

            ResetCounters();

            RestartWords();

            IsTestCompleted = false;

            NumberOfSeconds = selected_btn;

            CurrentBtn = selected_btn;
            sbtnTimeModes.Select(selected_btn.ToString());
            sbtnTimeModes.SelectedColor = color(settings.SelectColor);

            tabs.SelectTab(tabTyping);

            CanType();

            tbType.Focus();
        }

        private void ChangeNumberOfWords(short selected_btn)
        {
            Test.Mode = (enMode)selected_btn;

            ResetCounters();

            NumberOfWords = selected_btn;
            CurrentWords = new string[NumberOfWords];
            RestartWords();

            IsTestCompleted = false;

            CurrentBtn = selected_btn;
            sbtnWordsModes.Select(selected_btn.ToString());
            sbtnWordsModes.SelectedColor = color(settings.SelectColor);

            tabs.SelectTab(tabTyping);

            CanType();

            tbType.Focus();
        }

        private void StartTest()
        {
            tUpdateUI.Start();

            if(Test.IsTimeMode())
            {
                tbTimer.Text = SecondsCounter.ToString(@"mm\:ss");
            }
            else // Words mode
            {
                stopwatch.Start();
                tbWordsCounter.Text = $"{Test.CurrentWordCounter}/{NumberOfWords}";
            }

            if (tbLiveWPM.Text == "")
                tbLiveWPM.Text = "0";
        }

        private void ResetCounters()
        {
            tUpdateUI.Stop();

            stopwatch = new Stopwatch();
            SecondsCounter = TimeSpan.Zero;

            tbTimer.Text = "";
            tbLiveWPM.Text = "";
            tbWordsCounter.Text = "";
        }


        private void UpdateTestTimer()
        {
            if (Test.IsTimeMode())
            {
                SecondsCounter = SecondsCounter.Add(TimeSpan.FromSeconds(1));

                tbTimer.Text = SecondsCounter.ToString(@"mm\:ss");

                if (SecondsCounter.TotalSeconds >= NumberOfSeconds)
                {
                    IsTestCompleted = true;
                    tbType.ReadOnly = true;
                    ShowResults();
                    ResetCounters();
                    return;
                }
            }

            // For both modes
            tbLiveWPM.Text = Math.Round(CalcWPMForCurrentTest()).ToString();
        }

        private void PerformCtrlBackSpace(KeyEventArgs e)
        {
            e.SuppressKeyPress = true; // Prevent the default Backspace behavior (inserting space)

            tbType.Text = "";
        }
    }
}
