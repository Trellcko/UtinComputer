using System;
using UnityEngine;

namespace Trell.TestTaks.Core
{
    public interface IInputHandler
    {
        event Action<Vector2> TouchPressed;
        event Action<Vector2> TouchReleased;

        bool IsTouchPressed { get; }
        Vector2 TouchPosition { get; }
    }
}
