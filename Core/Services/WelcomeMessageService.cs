using System;

namespace Typing_Test.Core.Services
{
    public class WelcomeMessageService
    {
        private static readonly Random _random = new Random();

        private static readonly string[] _welcomeMessages =
        {
            // Classic & Friendly
            "Welcome back!",
            "Welcome!",
            "Good to see you again!",
            "Glad you're here!",
            "Hey there!",
            "Nice to have you back!",
            "Back for more?",
            "Ready to type?",
            "Let's begin!",
            "Let's get started!",
            "Welcome back, champ!",
            "Let's jump in!",
            "Welcome back, ready to improve?",
            "Good to have you here!",
            "Let’s get to work!",
            "Ready for another session?",
            "Back in action!",
            "Time to practice!",
            "Let’s make progress today!",
            "Another step forward!",
            "Let’s get typing!",

            // Motivational
            "The champ is back!",
            "Let's beat your high score!",
            "Time to level up your typing!",
            "Speed meets accuracy — let's go!",
            "Ready to break your record?",
            "Let's push your limits today!",
            "Faster than yesterday!",
            "Let's sharpen those skills!",
            "Stay focused and type on!",
            "Small improvements, big results!",
            "Let's aim for 100% accuracy!",
            "Keep improving!",
            "Consistency builds speed!",
            "Today's goal: Faster & Better!",
            "Push your limits.",
            "Beat yesterday's performance?",
            "Every test makes you better.",
            "Progress starts now!",
            "Chase your best score!",
            "Strive for accuracy.",
            "Discipline builds speed.",
            "Stay consistent.",

            // Competitive
            "Think you can go faster?",
            "New session, new record?",
            "Ready for the challenge?",
            "Let's see your speed!",
            "Let's see what you've got!",
            "Time to dominate the keyboard!",
            "Can you beat your best?",
            "Can you beat your record?",
            "Ready to outperform yourself?",
            "Can you go even faster?",
            "Break your limits.",
            "New record incoming?",
            "Prove your speed!",
            "Let’s set a new benchmark.",
            "Time to compete with yourself.",
            "Push for a new high.",
            "Challenge accepted?",
            "This session?",

            // Fun & Clean
            "Fingers ready?",
            "Keyboard warmed up?",
            "Let's make those keys jealous!",
            "Time to fly across the keyboard!",
            "Let's make magic happen!",
            "Ready to make sparks fly?",
            "Speed mode activated!",
            "Focus mode: ON",
            "Coffee ready? Let's type!",
            "Let's wake up those fingers!",
            "Stretch those typing muscles!",
            "Click-clack time!",
            "Let's make it fast and flawless!",
            "Let your fingers lead.",
            "Smooth typing ahead.",
            "Stay in rhythm.",
            "Let's lock in!",
            "Keep the momentum.",
            "Focus and fly.",
            "Let’s type fast!",

            // Short & Minimal
            "Let's type!",
            "Go!",
            "Ready.",
            "Start strong.",
            "Game on.",
            "Let's focus.",
            "Let's go!",
            "Type time.",
            "Back at it.",
            "Let’s improve.",
            "Keep going.",
            "Stay ready!",
            "Keep pushing.",

            // Skill-Oriented
            "Speed comes with practice.",
            "Focus on every keystroke!",
            "Let's train fingers.",
            "Let's build muscle memory.",
            "Consistency wins.",
            "Improve your rhythm.",
            "Stay steady!",
            "Typing is a skill — train it.",

            // Returning User
            "Welcome back, legend!",
            "Back to improve?",
            "Ready to beat your record?",
            "Let's go beyond your previous best!",
            "Your keyboard missed you!",
            "Back for another record?",
            "Let's continue your progress!",
            "Improvement never stops!",
            "Let's climb higher today!",

            // Light Humor
            "Try not to break the keyboard!",
            "No typos allowed!",
            "Fast fingers incoming!",
            "Speed demons only!",
            "Let's make autocorrect proud!"
        };

        public static string GetRandomWelcomeMessage()
        {
            int index = _random.Next(_welcomeMessages.Length);
            return _welcomeMessages[index];
        }
    }
}
