using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;


namespace Typing_Test
{
    public enum enQuickRestart { Off,Tab,Enter}
    public enum enKeyboardState { Off,Static,React,Next}

    public class AppSettings
    {
        public enMode Mode { get; set; }

        // these are HTML colors
        public string FormBackColor    {get;set; } 
        public string FontColor        {get;set; }
        public string CurrentWordColor {get;set; }
        public string CorrectWordColor {get;set; }
        public string WrongWordColor   {get;set; }
        public string SelectColor      {get;set; }
        public string TypeBarColor     {get;set; }
        public string CountersColor    {get;set; }
        public string KeyHighlightColor    {get;set; }

        public FormWindowState WindowState      {get;set; } // Normal, Maximized, Minimized
        public FormBorderStyle FormBorderStyle  {get;set; }

        public string SelectedLanguage {get;set; }

        public bool TypeBarVisible { get; set; }
        public bool LiveWPM { get; set; }

        
        public enKeyboardState KeyboardState { get; set; }
        public enQuickRestart QuickRestart { get; set; }


        public static Color color(string HtmlColor)
        => ColorTranslator.FromHtml(HtmlColor);
        
        public static string color(Color objectColor)
        => ColorTranslator.ToHtml(objectColor);
        

        public static Color InvertColor(Color originalColor)
        {
            int invertedR = 255 - originalColor.R;
            int invertedG = 255 - originalColor.G;
            int invertedB = 255 - originalColor.B;

            return Color.FromArgb(originalColor.A, invertedR, invertedG, invertedB);
        }

        public static AppSettings DefaultValues()
        {
            return new AppSettings
            {
                Mode = enMode.Time15,

                FormBackColor = color(Color.Black),
                FontColor = color(Color.FromArgb(60, 77, 120)),
                CurrentWordColor = color(Color.DodgerBlue),
                CorrectWordColor = color(Color.Green),
                WrongWordColor = color(Color.Red),
                SelectColor = color(Color.DodgerBlue),
                TypeBarColor = color(Color.DodgerBlue),
                CountersColor = color(Color.DodgerBlue),
                KeyHighlightColor = color(Color.DodgerBlue),

                SelectedLanguage = "English",

                WindowState = FormWindowState.Normal,
                FormBorderStyle = FormBorderStyle.Fixed3D,

                KeyboardState = enKeyboardState.Next,
                TypeBarVisible = true,
                LiveWPM = true,

                QuickRestart = enQuickRestart.Off
            };
        }


        public static AppSettings Deserialize(string JsonString)
        {
            return JsonSerializer.Deserialize<AppSettings>(JsonString);
        }

        private static string JsonString()
        {
            return File.ReadAllText("Settings.json");
        }

        public static void SaveToFile(AppSettings settings)
        {
            File.WriteAllText(Global.JsonSettingsPath, Serialize(settings));
        }

        public static AppSettings LoadFromFile()
        {
            return Deserialize(JsonString());
        }

        public static string Serialize(AppSettings settings)
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            return JsonSerializer.Serialize(settings,options);
        }
        
    }
}
