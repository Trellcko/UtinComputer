using System;

namespace Trell.TestTaks.Core
{
    public interface IGameBehaviour
    {
        event Action<GameState> StateChanged;
        event Action GameStarted;
        event Action GameLost;
        event Action GameWon;

        GameState CurrentState { get; }

        void SetState(GameState state);
    }
}
