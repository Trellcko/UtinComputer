using System;
using UnityEngine;

namespace Trell.TestTaks.Core
{
    public sealed class GameBehaviour : IGameBehaviour
    {
        public event Action<GameState> StateChanged;
        public event Action GameStarted;
        public event Action GameLost;
        public event Action GameWon;

        public GameState CurrentState { get; private set; } = GameState.PlayerTurn;

        public void SetState(GameState state)
        {
            if (CurrentState == state)
            {
                return;
            }

            GameState previousState = CurrentState;
            CurrentState = state;
            Debug.Log($"Game state changed: {previousState} -> {CurrentState}");
            StateChanged?.Invoke(CurrentState);

            switch (CurrentState)
            {
                case GameState.PlayerTurn:
                    GameStarted?.Invoke();
                    break;
                case GameState.ShootResolving:
                case GameState.PlayerMoving:
                    break;
                case GameState.Lose:
                    GameLost?.Invoke();
                    break;
                case GameState.Win:
                    GameWon?.Invoke();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
