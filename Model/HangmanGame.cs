using System;
using System.Collections.Generic;
using System.Linq;

namespace HangmanGame.Model
{
    public class HangmanLogic : GameBase
    {
        private readonly string _wordToGuess;
        private readonly List<char> _correctGuesses = new();
        private readonly List<char> _allGuesses = new();
        private int _wrongStreak;

        public HangmanLogic(string wordToGuess) => _wordToGuess = wordToGuess.ToUpper();

        public override void Guess(char character)
        {
            character = char.ToUpper(character);
            if (_allGuesses.Contains(character) || GameStatus != GameStatus.Ongoing) return;

            _allGuesses.Add(character);

            if (_wordToGuess.Contains(character))
            {
                _correctGuesses.Add(character);
                _wrongStreak = 0;
            }
            else
            {
                _wrongStreak++;
            }

            CheckGameStatus();
        }

        private void CheckGameStatus()
        {
            if (_wrongStreak >= 3)
            {
                GameStatus = GameStatus.PlayerLost;
                OnGameEnded();
                return;
            }

            if (_wordToGuess.All(letter => _correctGuesses.Contains(letter)))
            {
                GameStatus = GameStatus.PlayerWon;
                OnGameEnded();
            }
        }

        public int AttemptsLeft => 3 - _wrongStreak;

        public override void DisplayUI()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Attempts Left: {AttemptsLeft} / 3\n");
            Console.ResetColor();

            DrawHangman(_wrongStreak);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nWord: " + DisplayWord(_wordToGuess, _correctGuesses));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nGuessed Letters: " + string.Join(", ", _allGuesses.OrderBy(c => c)));
            Console.ResetColor();
        }

        private string DisplayWord(string word, List<char> correctGuesses)
            => string.Join(" ", word.Select(c => correctGuesses.Contains(c) ? c : '_'));

        private void DrawHangman(int wrongStreak)
        {
            if (wrongStreak == 0) return;

            string[] hangman = new string[8];
            hangman[0] = "_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _";
            hangman[1] = "           |";
            hangman[2] = "           |";
            hangman[3] = "           |";
            hangman[4] = "           |";
            hangman[5] = "           |";
            hangman[6] = "           |";
            hangman[7] = "_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _";

            if (wrongStreak == 2)
            {
                hangman[1] = "           |            |";
                hangman[2] = "           |            |";
                hangman[3] = "           |            O";
            }
            else if (wrongStreak >= 3)
            {
                hangman[1] = "           |            |";
                hangman[2] = "           |            |";
                hangman[3] = "           |            O";
                hangman[4] = "           |           /|\\";
                hangman[5] = "           |           / \\";
            }

            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var line in hangman)
                Console.WriteLine(line);
            Console.ResetColor();
        }
    }
}
