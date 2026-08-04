using DG.Tweening;
using Trell.TestTaks.Core;
using Trell.TestTaks.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.Gameplay.Doors
{
    public sealed class Door : MonoBehaviour
    {
        [SerializeField] private Transform _doorPanel;
        [SerializeField, Range(-170f, 170f)] private float _openAngle = 100f;
        [SerializeField, Min(0f)] private float _openDuration = 0.75f;

        private IGameBehaviour _gameBehaviour;
        private Tween _openTween;
        private bool _isSubscribed;
        private bool _isOpen;

        [Inject]
        private void Construct(IGameBehaviour gameBehaviour)
        {
            _gameBehaviour = gameBehaviour;
            Subscribe();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable()
        {
            Unsubscribe();
            _openTween?.Kill();
            _openTween = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerShooting>() != null)
            {
                _gameBehaviour.SetState(GameState.Win);
            }
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Win)
            {
                Open();
            }
        }

        private void Open()
        {
            if (_isOpen)
            {
                return;
            }

            _isOpen = true;
            Transform panel = _doorPanel != null ? _doorPanel : transform;
            Quaternion closedRotation = panel.rotation;
            float halfWidth = panel.lossyScale.x * 0.5f;
            Vector3 hingePosition = panel.position - panel.right * halfWidth;

            _openTween = DOTween.To(
                    () => 0f,
                    progress =>
                    {
                        Quaternion rotation = Quaternion.AngleAxis(
                            _openAngle * progress,
                            Vector3.up) * closedRotation;
                        panel.SetPositionAndRotation(
                            hingePosition + rotation * Vector3.right * halfWidth,
                            rotation);
                    },
                    1f,
                    _openDuration)
                .SetEase(Ease.InOutBack)
                .OnComplete(() => _openTween = null);
        }

        private void Subscribe()
        {
            if (_isSubscribed || _gameBehaviour == null)
            {
                return;
            }

            _gameBehaviour.StateChanged += OnStateChanged;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _gameBehaviour == null)
            {
                return;
            }

            _gameBehaviour.StateChanged -= OnStateChanged;
            _isSubscribed = false;
        }
    }
}
