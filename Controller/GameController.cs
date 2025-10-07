using System;
using HangmanGame.Model;
using HangmanGame.View;

namespace HangmanGame.Controller
{
    public class GameController
    {
        private GameBase game;
        private string category;

        public void StartGame()
        {
            WordBank.LoadFromCSV("clues.csv");

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                ConsoleView.ShowHeader();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Choose Mode:");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. User");
                Console.WriteLine("3. Exit");
                Console.ResetColor();

                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AdminLogin();
                        break;
                    case "2":
                        StartUserMode();
                        break;
                    case "3":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Try again.");
                        break;
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nThanks for playing! Goodbye");
            Console.ResetColor();
        }

        private void AdminLogin()
        {
            Console.Write("\nEnter Admin Password: ");
            string password = Console.ReadLine();

            if (password == "admin123")
                AdminMenu();
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Incorrect Password!");
                Console.ResetColor();
                Console.ReadKey();
            }
        }

        private void AdminMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Admin Menu");
                Console.ResetColor();

                Console.WriteLine("1. Add new word");
                Console.WriteLine("2. View all words");
                Console.WriteLine("3. Back");

                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("\nEnter Category: ");
                        string category = Console.ReadLine();

                        Console.Write("Enter Word: ");
                        string word = Console.ReadLine();

                        WordBank.AddWord(category, word);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Word added successfully!");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("\nAll Words:");
                        WordBank.DisplayAllWords();
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        private void StartUserMode()
        {
            bool continuePlaying = true;
            while (continuePlaying)
            {
                var (word, selectedCategory) = WordBank.GetRandomWord();
                category = selectedCategory;
                game = new HangmanLogic(word);
                game.GameEnded += OnGameEnded;

                while (game.GameStatus == GameStatus.Ongoing)
                {
                    Console.Clear();
                    ConsoleView.ShowHeader();
                    ConsoleView.ShowCategory(category);
                    ConsoleView.ShowGameUI(game);

                    char guess = ConsoleView.GetPlayerGuess();
                    game.Guess(guess);
                }

                continuePlaying = ConsoleView.AskContinue();
            }
        }

        private void OnGameEnded()
        {
            Console.Clear();
            ConsoleView.ShowHeader();
            ConsoleView.ShowCategory(category);
            ConsoleView.ShowGameUI(game);

            if (game.GameStatus == GameStatus.PlayerWon)
                ConsoleView.ShowWinMessage();
            else
            {
                if (game is HangmanLogic hangmanGame)
                {
                    var field = typeof(HangmanLogic)
                        .GetField("_wordToGuess", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    string word = field?.GetValue(hangmanGame)?.ToString() ?? "";
                    ConsoleView.ShowLossMessage(word);
                }
            }
        }
    }
}
