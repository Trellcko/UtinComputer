using System;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Zenject;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Trell.TestTaks.Core
{
    public sealed class InputHandler : IInputHandler, IInitializable, IDisposable
    {
        private Finger _activeFinger;

        public event Action<Vector2> TouchPressed;
        public event Action<Vector2> TouchReleased;

        public bool IsTouchPressed { get; private set; }
        public Vector2 TouchPosition { get; private set; }

        public void Initialize()
        {
            EnhancedTouchSupport.Enable();
            EnhancedTouch.onFingerDown += OnFingerDown;
            EnhancedTouch.onFingerMove += OnFingerMove;
            EnhancedTouch.onFingerUp += OnFingerUp;
        }

        public void Dispose()
        {
            EnhancedTouch.onFingerDown -= OnFingerDown;
            EnhancedTouch.onFingerMove -= OnFingerMove;
            EnhancedTouch.onFingerUp -= OnFingerUp;

            _activeFinger = null;
            IsTouchPressed = false;
            EnhancedTouchSupport.Disable();
        }

        private void OnFingerDown(Finger finger)
        {
            if (IsTouchPressed)
            {
                return;
            }

            _activeFinger = finger;
            IsTouchPressed = true;
            TouchPosition = finger.screenPosition;
            TouchPressed?.Invoke(TouchPosition);
        }

        private void OnFingerMove(Finger finger)
        {
            if (!IsTouchPressed || finger != _activeFinger)
            {
                return;
            }

            TouchPosition = finger.screenPosition;
        }

        private void OnFingerUp(Finger finger)
        {
            if (!IsTouchPressed || finger != _activeFinger)
            {
                return;
            }

            TouchPosition = finger.screenPosition;
            _activeFinger = null;
            IsTouchPressed = false;
            TouchReleased?.Invoke(TouchPosition);
        }
    }
}
