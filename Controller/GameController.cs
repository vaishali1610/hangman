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

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nThanks for playing! Goodbye 🎮");
            Console.ResetColor();
        }

        private void OnGameEnded()
        {
            Console.Clear();
            ConsoleView.ShowHeader();
            ConsoleView.ShowCategory(category);
            ConsoleView.ShowGameUI(game);

            if (game.GameStatus == GameStatus.PlayerWon)
            {
                ConsoleView.ShowWinMessage();
            }
            else
            {
                if (game is HangmanLogic hangmanGame)
                {
                    var field = typeof(HangmanLogic).GetField("_wordToGuess", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    string word = field?.GetValue(hangmanGame)?.ToString() ?? "";
                    ConsoleView.ShowLossMessage(word);
                }
            }
        }
    }
}
