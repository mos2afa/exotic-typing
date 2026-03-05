using System.Drawing;
using System.Windows.Forms;
using static Typing_Test.AppSettingsHelper;


namespace Typing_Test
{
    public enum enQuickRestart { Off,Tab,Enter}
    public enum enKeyboardState { Off,Static,React,Next}

    public class AppSettings
    {
        public enMode Mode { get; set; }
        public string Language { get; set; }


        // these are HTML colors
        public string MainColor         {get;set; }
        public string BackColor     {get;set; } 
        public string FontColor         {get;set; }
        public string CurrentWordColor  {get;set; }
        public string CorrectWordColor  {get;set; }
        public string WrongWordColor    {get;set; }
        public string TypeBarColor      {get;set; }
        public string CountersColor     {get;set; }
        public string KeyHighlightColor {get;set; }

        public FormWindowState WindowState      {get;set; } // Normal, Maximized, Minimized
        public FormBorderStyle FormBorderStyle  {get;set; }

        public bool TypeBarVisible { get; set; }
        public bool LiveWPM { get; set; }
        
        public enKeyboardState KeyboardState { get; set; }
        public enQuickRestart QuickRestart { get; set; }

        public int KeyHighlightDuration { get; set; }

        public static AppSettings DefaultValues()
        {
            return new AppSettings
            {
                Mode = enMode.Time15,
                Language = "English",

                BackColor = color(Color.Black),
                FontColor = color(Color.FromArgb(60, 77, 120)),
                CurrentWordColor = color(Color.DodgerBlue),
                CorrectWordColor = color(Color.Green),
                WrongWordColor = color(Color.Red),
                MainColor = color(Color.DodgerBlue),
                TypeBarColor = color(Color.DodgerBlue),
                CountersColor = color(Color.DodgerBlue),
                KeyHighlightColor = color(Color.DodgerBlue),

                WindowState = FormWindowState.Normal,
                FormBorderStyle = FormBorderStyle.Fixed3D,

                TypeBarVisible = true,
                LiveWPM = true,

                KeyboardState = enKeyboardState.Next,
                QuickRestart = enQuickRestart.Off,

                KeyHighlightDuration = 100,
            };
        }
    }
}
