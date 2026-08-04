using DG.Tweening;
using Trell.TestTaks.Core;
using Trell.TestTaks.Gameplay.Enemies;
using Trell.TestTaks.Gameplay.Doors;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.Gameplay.Player
{
    public sealed class PlayerProgression : MonoBehaviour
    {
        private const int CastBufferSize = 32;

        [SerializeField] private ParticleSystem _particle;
        [SerializeField] private Collider _playerCollider;
        [SerializeField, Min(0f)] private float _pathCheckRadius = 1f;
        [SerializeField, Min(0f)] private float _stopBeforeEnemy = 5f;
        [SerializeField, Min(0f)] private float _stopBeforeDoor = 0.5f;
        [SerializeField, Min(0f)] private float _castDistance = 100f;
        [SerializeField, Min(0.01f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _pullbackDistance = 0.5f;
        [SerializeField, Min(0f)] private float _pullbackDuration = 0.2f;

        private readonly RaycastHit[] _castBuffer = new RaycastHit[CastBufferSize];
        private IGameBehaviour _gameBehaviour;
        private Vector3 _spawnPosition;
        private Tween _moveTween;

        [Inject]
        private void Construct(IGameBehaviour gameBehaviour) => _gameBehaviour = gameBehaviour;

        private void Awake()
        {
            _spawnPosition = transform.position;
        }

        private void OnEnable() => _gameBehaviour.StateChanged += OnStateChanged;

        private void OnDisable()
        {
            _gameBehaviour.StateChanged -= OnStateChanged;
            _moveTween?.Kill();
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.PlayerMoving)
            {
                Advance();
            }
        }

        private void Advance()
        {
            if (TryGetAdvanceTarget(out Vector3 target, out bool targetIsDoor))
            {
                MoveTo(target, targetIsDoor);
                return;
            }

            _gameBehaviour.SetState(GameState.PlayerTurn);
        }

        private bool TryGetAdvanceTarget(out Vector3 target, out bool targetIsDoor)
        {
            target = transform.position;
            targetIsDoor = false;
            Bounds bounds = _playerCollider.bounds;
            Vector3 direction = transform.forward;
            int hitCount = Physics.SphereCastNonAlloc(
                bounds.center, _pathCheckRadius, direction, _castBuffer,
                _castDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Collide);

            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = _castBuffer[i].collider;
                if (hitCollider.transform.IsChildOf(transform)) continue;

                bool isDoor = hitCollider.GetComponentInParent<Door>() != null;
                bool isEnemy = hitCollider.GetComponentInParent<Enemy>() != null;
                if ((!isDoor && !isEnemy) || _castBuffer[i].distance >= nearestDistance) continue;

                nearestDistance = _castBuffer[i].distance;
                targetIsDoor = isDoor;
            }

            if (float.IsPositiveInfinity(nearestDistance))
            {
                return false;
            }

            float stopDistance = targetIsDoor ? _stopBeforeDoor : _stopBeforeEnemy;
            float travelDistance = Mathf.Max(0f, nearestDistance - stopDistance);
            target = transform.position + direction * travelDistance;

            float spawnProjection = Vector3.Dot(target - _spawnPosition, direction);
            if (spawnProjection < 0f) target = _spawnPosition;

            return target != transform.position;
        }

        private void MoveTo(Vector3 target, bool targetIsDoor)
        {
            _particle.Play();
            Vector3 direction = transform.forward;

            Vector3 pullbackTarget = transform.position - direction * _pullbackDistance;
            float pullbackProjection = Vector3.Dot(pullbackTarget - _spawnPosition, direction);
            if (pullbackProjection < 0f) pullbackTarget = _spawnPosition;

            
            float pullbackTravel = Vector3.Distance(transform.position, pullbackTarget);
            float actualPullbackDuration = _pullbackDistance > 0f
                ? _pullbackDuration * (pullbackTravel / _pullbackDistance)
                : 0f;
            float forwardDistance = Vector3.Distance(pullbackTarget, target);

            _moveTween?.Kill();
            _moveTween = DOTween.Sequence()
                .Append(transform.DOMove(pullbackTarget, actualPullbackDuration)
                    .SetEase(Ease.OutQuad))
                .Append(transform.DOMove(target, forwardDistance / _moveSpeed)
                    .SetEase(Ease.InOutQuad))
                .OnComplete(() =>
                {
                    _moveTween = null;
                    _particle.Stop();
                    if (_gameBehaviour.CurrentState == GameState.PlayerMoving)
                    {
                        _gameBehaviour.SetState(
                            targetIsDoor ? GameState.Win : GameState.PlayerTurn);
                    }
                });

        }

        private void OnDrawGizmosSelected()
        {
            Vector3 start = _playerCollider != null
                ? _playerCollider.bounds.center
                : transform.position;
            Vector3 direction = transform.forward;
            Vector3 end = start + direction * _castDistance;
            Vector3 rightOffset = transform.right * _pathCheckRadius;
            Vector3 upOffset = transform.up * _pathCheckRadius;

            Gizmos.color = new Color(0f, 0.75f, 1f, 0.8f);
            Gizmos.DrawWireSphere(start, _pathCheckRadius);
            Gizmos.DrawWireSphere(end, _pathCheckRadius);
            Gizmos.DrawLine(start + rightOffset, end + rightOffset);
            Gizmos.DrawLine(start - rightOffset, end - rightOffset);
            Gizmos.DrawLine(start + upOffset, end + upOffset);
            Gizmos.DrawLine(start - upOffset, end - upOffset);

        }
    }
}
