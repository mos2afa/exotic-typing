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
        private bool IsCurrentWordTypedCorrectly()
            => tbType.Text.Equals(CurrentWord);

        private bool IsInTypingArea()
            => tabs.SelectedTab == tabTyping || tabs.SelectedTab == tabResult;

        private bool AreAllWordsTyped()
            => Index_CurrentWord >= NumberOfWords;

        private bool IsWordTypingFinished()
            => tbType.Text.EndsWith(" ");


        private void RestartWords(bool Repeat = false)
        {
            rtbWords.SelectAll();
            rtbWords.SelectionColor = color(Settings.FontColor);
            rtbWords.SelectionBackColor = this.BackColor;

            if(!Repeat)
            {
                if (AllLanguageWords == null)
                    AllLanguageWords = Languages.GetLanguageWords(Settings.Language).Split(' ');

                CurrentWords = Logic.FillRandomWords(AllLanguageWords, NumberOfWords);
                rtbWords.Text = Logic.ConvertStringArrayToString(CurrentWords);
            }

            SetFirstWordColor();

            rtbWords.Select(0, 1);
            rtbWords.ScrollToCaret();
        }

        public void SetFirstWordColor()
        {
            Index_FirstCharOfCurrentWord = 0;
            rtbWords.Select(Index_FirstCharOfCurrentWord, CurrentWords[0].Length);
            rtbWords.SelectionColor = color(Settings.CurrentWordColor);
        }


        private void ResetTest(bool RepeatWords = false)
        {
            ResetCounters();

            if (!IsInTypingArea())
                return;

            if (tabs.SelectedTab == tabTyping)
                Test = new TestInfo(Settings.Language, Settings.Mode);

            RestartWords(RepeatWords);
            ResetCounters();

            tbType.ReadOnly = false;

            if (Settings.KeyboardState == enKeyboardState.Next)
                HighLightNextCharacter();
            else
                ResetKeyboard();

            tbType.Text = "";
            tbType.FocusColor = color(Settings.MainColor);
            tbType.Focus();
        }

        

        private void CheckEachCharInCurrentWord()
        {
            if (AreAllWordsTyped()) return;

            rtbWords.Select(Index_FirstCharOfCurrentWord, CurrentWord.Length);

            if (Logic.CheckEachChar(tbType.Text, CurrentWord))
                rtbWords.SelectionBackColor = rtbWords.BackColor;
            else
                rtbWords.SelectionBackColor = color(Settings.WrongWordColor);
        }

        private void tbTypeTextChanged()
        {
            if(Settings.KeyboardState == enKeyboardState.Next)
                HighLightNextCharacter();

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

                    SetPrevWordColor(color(Settings.CorrectWordColor));
                }
                else
                {
                    Test.WrongWords++;
                    Test.WrongStrokes += CurrentWord.Length;

                    SetPrevWordColor(color(Settings.WrongWordColor));
                }

                rtbWords.SelectionBackColor = rtbWords.BackColor;

                UpdateIndexOfFirstCharOfCurrentWord();

                Index_CurrentWord++;
                tbWordsCounter.Text =  $"{Index_CurrentWord}/{NumberOfWords}";

                SetCurrentWordColor();

                rtbWords.ScrollToCaret();

                tbType.Text = "";

                if (AreAllWordsTyped())
                {
                    EndTheTest();
                }
            }
        }

        private void SetPrevWordColor(Color color)
        {
            rtbWords.Select(Index_FirstCharOfCurrentWord, CurrentWord.Length);

            rtbWords.SelectionColor = color;
        }

        private void UpdateIndexOfFirstCharOfCurrentWord()
        {
            Index_FirstCharOfCurrentWord += CurrentWord.Length + 1;
        }

        private void SetCurrentWordColor()
        {
            if (!AreAllWordsTyped())
            {
                rtbWords.Select(Index_FirstCharOfCurrentWord, CurrentWord.Length);
                rtbWords.SelectionColor = color(Settings.CurrentWordColor);
            }
        }        

        private double CalcWPMForCurrentTest(bool raw = false)
        {
            double ElapsedMilliseconds = 0.00;

            if(Test.Mode.IsTimeMode())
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
            if (Index_CurrentWord == 0)
                return 0.0;
            else
                return Logic.CalcAccuracy(Test.CorrectStrokes, Test.WrongStrokes);
        }

        private void ShowResults()
        {
            tabs.SelectTab(tabResult);

            Test.Language = cbLanguage.SelectedItem.ToString();
            Test.WPM = Math.Round(CalcWPMForCurrentTest(),2);
            Test.Accuracy = Math.Round(CalcAccuracyForCurrentTest(),2);
            Test.DurationSeconds = Math.Round(Test.Mode.IsTimeMode()? SecondsCounter.TotalSeconds :stopwatch.Elapsed.TotalSeconds,2);
            Test.RawWPM = Math.Round(CalcWPMForCurrentTest(true), 2);

            rtbTestType.Text = $"{Test.Mode}\n{Test.Language}";
            rtbAccuracy.Text = Test.Accuracy.ToString("F0") + "%";
            rtbFinalWPM.Text = Convert.ToInt16(Test.WPM).ToString();
            rtbDuration.Text = Test.DurationSeconds.ToString("F0") +"s";
            rtbWordsCounter.Text = $"{Test .CorrectWords}/{Test.WrongWords}";
            rtbCharacters.Text = $"{Test.CorrectStrokes}/{Test.WrongStrokes}";
            rtbRawWPM.Text = Convert.ToInt16(Test.RawWPM).ToString();

            Diff_WPM = Test.WPM - TestRepository.GetMaxWPM(Test.Language,Test.Mode);

            if (Diff_WPM >0)
                pbBest.Show();
            else
                pbBest.Hide();

            Test.TestDate = DateTime.Now;

            if(Test.WPM > 0 && Test.Accuracy > 0)
                TestRepository.AddTest(Test);

            tbType.Focus();
        }

        private void CanType()
        {
            tbType.ReadOnly = !rtbWords.Visible;
        }

        private void ChangeNumberOfSeconds(enMode Mode)
        {
            Settings.Mode = Mode;
            Test.Mode = Mode;

            Test = new TestInfo(Settings.Language, Settings.Mode);

            ResetTest(false);

            IsTestCompleted = false;

            NumberOfSeconds = (short)Mode;

            sbtnTimeModes.Select(Mode.ToString());
            sbtnTimeModes.SelectedColor = color(Settings.MainColor);

            tabs.SelectTab(tabTyping);

            CanType();

            tbType.Focus();
        }

        private void ChangeNumberOfWords(enMode Mode)
        {
            Settings.Mode = Mode;
            Test.Mode = Mode;

            NumberOfWords = (short)Mode;
            CurrentWords = new string[NumberOfWords];

            Test = new TestInfo(Settings.Language, Settings.Mode);

            ResetTest(false);

            IsTestCompleted = false;

            sbtnWordsModes.Select(Mode.ToString());
            sbtnWordsModes.SelectedColor = color(Settings.MainColor);

            tabs.SelectTab(tabTyping);

            CanType();

            tbType.Focus();
        }

        private void StartTest()
        {
            tUpdateUI.Start();

            if (tbLiveWPM.Text == "") // reach here once every test.
            {
                tbLiveWPM.Text = "0";
                TestRepository.IncrementTestsStarted();
            }

            // to show the Timer/WordsCounter for the first second/char.
            if (Test.Mode.IsTimeMode())
            {
                tbTimer.Text = SecondsCounter.ToString(@"mm\:ss");
            }
            else // Words mode
            {
                stopwatch.Start();
                tbWordsCounter.Text = $"{Index_CurrentWord}/{NumberOfWords}";
            }
        }

        private void ResetCounters()
        {
            tUpdateUI.Stop();

            stopwatch = new Stopwatch();
            SecondsCounter = TimeSpan.Zero;

            Index_CurrentWord = 0;

            tbTimer.Text = "";
            tbLiveWPM.Text = "";
            tbWordsCounter.Text = "";
        }

        void EndTheTest()
        {
            IsTestCompleted = true;
            tbType.ReadOnly = true;
            ShowResults();
            ResetCounters();
            tbType.FocusColor = Color.White;
        }

        private void UpdateTestTimer()
        {
            if (Test.Mode.IsTimeMode())
            {
                SecondsCounter = SecondsCounter.Add(TimeSpan.FromSeconds(1));

                tbTimer.Text = SecondsCounter.ToString(@"mm\:ss");

                if (SecondsCounter.TotalSeconds >= NumberOfSeconds)
                {
                    EndTheTest();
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
