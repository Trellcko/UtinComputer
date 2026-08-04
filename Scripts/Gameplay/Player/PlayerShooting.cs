using UnityEngine;
using Zenject;
using Trell.TestTaks.Core;
using Trell.TestTaks.Gameplay.Bullets;

namespace Trell.TestTaks.Gameplay.Player
{
    public sealed class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private Bullet _bulletPrefab;
        [SerializeField] private Collider _playerCollider;
        [SerializeField, Min(0f)] private float _bulletSpawnGap = 0.05f;

        [Header("Size Settings")]
        [SerializeField, Min(0f)] private float _minimumShotSize = 0.1f;
        [SerializeField, Min(0f)] private float _sizeDrainSpeed = 0.25f;
        [SerializeField, Min(0f)] private float _gameOverSize = 0.2f;

        private IInputHandler _inputHandler;
        private IGameBehaviour _gameBehaviour;
        private DiContainer _container;
        private bool _isSubscribed;
        private bool _isCharging;
        private float _currentSize;
        private float _collectedShotSize;
        private Bullet _currentBullet;

        public float CurrentSize => _currentSize;
        public float CollectedShotSize => _collectedShotSize;

        [Inject]
        private void Construct(
            IInputHandler inputHandler,
            IGameBehaviour gameBehaviour,
            DiContainer container)
        {
            _inputHandler = inputHandler;
            _gameBehaviour = gameBehaviour;
            _container = container;
            Subscribe();
        }

        private void Awake()
        {
            _currentSize = transform.localScale.x;
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void Update()
        {
            if (!_isCharging || _gameBehaviour.CurrentState != GameState.PlayerTurn)
            {
                return;
            }

            DrainSize(_sizeDrainSpeed * Time.deltaTime);
        }

        private void OnDisable()
        {
            Unsubscribe();
            _isCharging = false;
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void OnTouchPressed(Vector2 screenPosition)
        {
            if (_isCharging || _gameBehaviour.CurrentState != GameState.PlayerTurn)
            {
                return;
            }

            _collectedShotSize = 0f;
            _currentBullet = _container.InstantiatePrefabForComponent<Bullet>(
                _bulletPrefab,
                GetBulletSpawnPosition(),
                transform.rotation,
                null);
            _isCharging = true;
            DrainSize(_minimumShotSize);
        }

        private void OnTouchReleased(Vector2 screenPosition)
        {
            if (!_isCharging)
            {
                return;
            }

            _isCharging = false;

            if (_gameBehaviour.CurrentState == GameState.PlayerTurn && _currentBullet != null)
            {
                _gameBehaviour.SetState(GameState.ShootResolving);
                _currentBullet.Launch();
                _currentBullet = null;
            }

            Debug.Log($"Shot size collected: {_collectedShotSize:F3}. Player size: {_currentSize:F3}", this);
        }

        private void DrainSize(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            float previousSize = _currentSize;
            _currentSize = Mathf.Max(0f, _currentSize - amount);
            float drainedSize = previousSize - _currentSize;
            _collectedShotSize += drainedSize;
            _currentBullet?.Feed(drainedSize);
            transform.localScale = Vector3.one * _currentSize;

            if (_currentSize >= _gameOverSize)
            {
                return;
            }

            _isCharging = false;
            Debug.Log($"Game over. Shot size collected: {_collectedShotSize:F3}. Player size: {_currentSize:F3}", this);
            _gameBehaviour.SetState(GameState.Lose);
        }

        private Vector3 GetBulletSpawnPosition()
        {
            if (_playerCollider == null)
            {
                return transform.position + transform.forward * _bulletSpawnGap;
            }

            Bounds bounds = _playerCollider.bounds;
            Vector3 direction = transform.forward;
            Vector3 extent = bounds.extents;
            float forwardExtent = Mathf.Abs(direction.x) * extent.x
                + Mathf.Abs(direction.y) * extent.y
                + Mathf.Abs(direction.z) * extent.z;

            return bounds.center + direction * (forwardExtent + _bulletSpawnGap);
        }

        private void Subscribe()
        {
            if (_isSubscribed || _inputHandler == null)
            {
                return;
            }

            _inputHandler.TouchPressed += OnTouchPressed;
            _inputHandler.TouchReleased += OnTouchReleased;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _inputHandler == null)
            {
                return;
            }

            _inputHandler.TouchPressed -= OnTouchPressed;
            _inputHandler.TouchReleased -= OnTouchReleased;
            _isSubscribed = false;
        }
    }
}
