using ClosedXML.Excel;
using DocumentFormat.OpenXml.Math;
using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace Typing_Test
{
    public enum enMode { Words10 = 10, Words25 = 25, Words50 = 50, Words100 = 100, Time15 = 15,Time30 = 30,Time60 = 60,Time120 = 120};

    public class TestInfo
    {
        public string Language { get; set; }
        public enMode Mode { get; set; }

        public double WPM { get; set; }
        public double RawWPM { get; set; }
        public double Accuracy { get; set; } 
        public double DurationSeconds { get; set; } 
        public int CorrectWords { get; set; } 
        public int WrongWords { get; set; }
        public int CorrectStrokes { get; set; }
        public int WrongStrokes { get; set; }

        public DateTime TestDate { get; set; }


        public TestInfo(string languageName,enMode mode)
        {
            Language = languageName;

            Mode = mode;

            WPM = 0.0;
            RawWPM = 0.0;
            Accuracy = 0.0;
            DurationSeconds = 0.0;
            CorrectWords = 0;
            WrongStrokes = 0;
            CorrectStrokes = 0;
            WrongWords = 0;

            TestDate = DateTime.Now;
        }

        public bool IsTimeMode()
        {
            return Mode.ToString().Contains("Time");
        }

        public bool IsWordsMode()
        {
            return !IsTimeMode();
        }
    }
}
