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
                    AllLanguageWords = Languages.GetLanguageWords(Settings.SelectedLanguage).Split(' ');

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
            {
                string Language = cbLanguage.SelectedText;
                TestInfo = new TestInfo(Language, TestInfo.Mode);
            }

            RestartWords(RepeatWords);
            ResetCounters();

            tbType.ReadOnly = false;

            if (Settings.KeyboardState == enKeyboardState.Next)
                HighLightNextCharacter();
            else
                ResetKeyboard();

            tbType.Text = "";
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
                    TestInfo.CorrectWords++;
                    TestInfo.CorrectStrokes += CurrentWord.Length + 1;

                    SetPrevWordColor(color(Settings.CorrectWordColor));
                }
                else
                {
                    TestInfo.WrongWords++;
                    TestInfo.WrongStrokes += CurrentWord.Length;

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
                    IsTestCompleted = true;
                    tbType.ReadOnly = true;
                    ShowResults();
                    ResetCounters();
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

            if(TestInfo.Mode.IsTimeMode())
                ElapsedMilliseconds = SecondsCounter.TotalSeconds*1000;
            else
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;

            if(!raw)
                return Logic.CalcWPM(TestInfo.CorrectStrokes + CorrectStrokesInCurrentWord, ElapsedMilliseconds);
            else
                return Logic.CalcWPM(TestInfo.CorrectStrokes + TestInfo.WrongStrokes + tbType.Text.Length, ElapsedMilliseconds);
        }

        private double CalcAccuracyForCurrentTest()
        {
            if (Index_CurrentWord == 0)
                return 0.0;
            else
                return Logic.CalcAccuracy(TestInfo.CorrectStrokes, TestInfo.WrongStrokes);
        }

        private void ShowResults()
        {
            tabs.SelectTab(tabResult);

            TestInfo.Language = cbLanguage.SelectedItem.ToString();
            TestInfo.WPM = Math.Round(CalcWPMForCurrentTest(),2);
            TestInfo.Accuracy = Math.Round(CalcAccuracyForCurrentTest(),2);
            TestInfo.DurationSeconds = Math.Round(TestInfo.Mode.IsTimeMode()? SecondsCounter.TotalSeconds :stopwatch.Elapsed.TotalSeconds,2);
            TestInfo.RawWPM = Math.Round(CalcWPMForCurrentTest(true), 2);

            rtbTestType.Text = $"{TestInfo.Mode}\n{TestInfo.Language}";
            rtbAccuracy.Text = TestInfo.Accuracy.ToString("F0") + "%";
            rtbFinalWPM.Text = Convert.ToInt16(TestInfo.WPM).ToString();
            rtbDuration.Text = TestInfo.DurationSeconds.ToString("F0") +"s";
            rtbWordsCounter.Text = $"{TestInfo .CorrectWords}/{TestInfo.WrongWords}";
            rtbCharacters.Text = $"{TestInfo.CorrectStrokes}/{TestInfo.WrongStrokes}";
            rtbRawWPM.Text = Convert.ToInt16(TestInfo.RawWPM).ToString();

            Diff_WPM = TestInfo.WPM - TestRepository.GetMaxWPM(TestInfo.Language,TestInfo.Mode);

            if (Diff_WPM >0)
                pbBest.Show();
            else
                pbBest.Hide();

            TestInfo.TestDate = DateTime.Now;

            TestRepository.AddTest(TestInfo);

            tbType.Focus();
        }

        private void CanType()
        {
            tbType.ReadOnly = !rtbWords.Visible;
        }

        private void ChangeNumberOfSeconds(enMode Mode)
        {
            Settings.Mode = Mode;
            TestInfo.Mode = Mode;

            TestInfo = new TestInfo(cbLanguage.SelectedText, TestInfo.Mode);

            ResetTest(false);

            IsTestCompleted = false;

            NumberOfSeconds = (short)Mode;

            sbtnTimeModes.Select(Mode.ToString());
            sbtnTimeModes.SelectedColor = color(Settings.SelectColor);

            tabs.SelectTab(tabTyping);

            CanType();

            tbType.Focus();
        }

        private void ChangeNumberOfWords(enMode Mode)
        {
            Settings.Mode = Mode;
            TestInfo.Mode = Mode;

            NumberOfWords = (short)Mode;
            CurrentWords = new string[NumberOfWords];

            TestInfo = new TestInfo(cbLanguage.SelectedText, TestInfo.Mode);

            ResetTest(false);

            IsTestCompleted = false;

            sbtnWordsModes.Select(Mode.ToString());
            sbtnWordsModes.SelectedColor = color(Settings.SelectColor);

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
            if (TestInfo.Mode.IsTimeMode())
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

        private void UpdateTestTimer()
        {
            if (TestInfo.Mode.IsTimeMode())
            {
                SecondsCounter = SecondsCounter.Add(TimeSpan.FromSeconds(1));

                tbTimer.Text = SecondsCounter.ToString(@"mm\:ss");

                if (SecondsCounter.TotalSeconds >= NumberOfSeconds)
                {
                    IsTestCompleted = true;
                    tbType.ReadOnly = true;
                    ShowResults();
                    tUpdateUI.Stop();
                    tbTimer.Text = "";
                    tbLiveWPM.Text = "";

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
