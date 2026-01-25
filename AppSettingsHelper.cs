using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typing_Test
{
    public static class AppSettingsHelper
    {
        public static enMode Mode(string Mode)
            => (enMode)Enum.Parse(typeof(enMode), Mode);

        public static enKeyboardState KeyboardState(string KeyboardState)
            => (enKeyboardState)Enum.Parse(typeof(enKeyboardState),KeyboardState);

        public static enQuickRestart QuickRestart(string QuickRestart)
            => (enQuickRestart)Enum.Parse(typeof(enQuickRestart), QuickRestart);


        public static bool IsTimeMode(this enMode Mode)
            => Mode.ToString().Contains("Time");
    }
}
