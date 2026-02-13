using System;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace Typing_Test
{
    public static class AppSettingsHelper
    {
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
            return JsonSerializer.Serialize(settings, options);
        }



        public static enMode Mode(string Mode)
            => (enMode)Enum.Parse(typeof(enMode), Mode);

        public static enKeyboardState KeyboardState(string KeyboardState)
            => (enKeyboardState)Enum.Parse(typeof(enKeyboardState),KeyboardState);

        public static enQuickRestart QuickRestart(string QuickRestart)
            => (enQuickRestart)Enum.Parse(typeof(enQuickRestart), QuickRestart);


        public static bool IsTimeMode(this enMode Mode)
            => Mode.ToString().Contains("Time");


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

        public static bool IsCloserToWhite(Color color)
        {
            // Calculate luminance (perceived brightness)
            double luminance = (0.299 * color.R +
                                0.587 * color.G +
                                0.114 * color.B);

            // If brightness is above midpoint (128), it's closer to white
            return luminance > 128;
        }
    }
}
