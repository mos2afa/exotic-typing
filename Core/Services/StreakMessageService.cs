using System;

namespace Typing_Test.Core.Services
{
    public class StreakMessageService
    {
        private static readonly Random _random = new Random();

        private static readonly string[] _streakMessages =
        {
            "Play today to keep your streak alive!",
            "Don't miss today. keep your streak going!",
            "Your streak is waiting. Play today!",
            "Stay consistent. Don’t break the streak!",
            "Protect your streak. Start a test now!",
            "Keep your daily streak strong!",
            "Maintain your streak. start typing!",
            "Keep the momentum. play today!",
            "Play today to keep your streak going!",
            "A quick session keeps the streak alive!",
            "Consistency builds streaks. Play today!",
            "One test today keeps you on track!",
            "Show up today. Keep the streak!",
            "Stay disciplined. don’t skip today!",
            "Stay committed. Keep your streak!",
            "Don’t skip today!",
            "Streak at risk!",
            "Protect your streak!",
            "Keep the streak!"
        };

        public static string GetRandomStreakMessage()
        {
            int index = _random.Next(_streakMessages.Length);
            return _streakMessages[index];
        }
    }
}
