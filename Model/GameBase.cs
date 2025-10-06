using System;

namespace HangmanGame.Model
{
    public delegate void GameStatusDelegate();

    public enum GameStatus
    {
        Ongoing,
        PlayerWon,
        PlayerLost
    }

    public abstract class GameBase
    {
        public GameStatus GameStatus { get; protected set; } = GameStatus.Ongoing;
        public event GameStatusDelegate GameEnded;

        public abstract void Guess(char character);
        public abstract void DisplayUI();

        protected void OnGameEnded()
        {
            GameEnded?.Invoke();
        }
    }
}
