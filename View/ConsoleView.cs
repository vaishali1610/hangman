using System;
using System.Linq;
using HangmanGame.Model;

namespace HangmanGame.View
{
    public static class ConsoleView
    {
        public static void ShowHeader()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Hangman word game\n");
            Console.ResetColor();
        }

        public static void ShowCategory(string category)
        {
            Console.WriteLine($"Category: {category}\n");
        }

        public static void ShowGameUI(GameBase game)
        {
            game.DisplayUI();
        }

        public static void ShowWinMessage()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nCongratulations! You guessed the word!");
            Console.ResetColor();
        }

        public static void ShowLossMessage(string word)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n Sorry, you lost. The word was: {word}");
            Console.ResetColor();
        }

        public static char GetPlayerGuess()
        {
            Console.Write("\nEnter a letter: ");
            return Console.ReadKey().KeyChar;
        }

        public static bool AskContinue()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nDo you want to play another round? (y/n): ");
            Console.ResetColor();
            string input = Console.ReadLine().Trim().ToLower();
            return input == "y";
        }
    }
}
