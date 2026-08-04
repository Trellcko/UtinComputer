using System;
using DG.Tweening;
using Trell.TestTaks.Effects;
using Trell.TestTaks.Gameplay.Enemies;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.Gameplay.Bullets
{
    [ExecuteAlways]
    public sealed class Bullet : MonoBehaviour
    {
        public static event Action ResolutionFinished;
        public static event Action ResolutionMissed;
        private const int OverlapBufferSize = 32;

        [SerializeField] private BulletRadius _bulletRadius;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Collider _collider;
        [SerializeField, Min(0f)] private float _radius = 2f;
        [SerializeField, Min(0f)] private float _baseBulletScale;
        [SerializeField, Min(0f)] private float _pullbackDistance = 0.5f;
        [SerializeField, Min(0f)] private float _pullbackDuration = 0.2f;
        [SerializeField, Min(0f)] private float _launchSpeed = 15f;
        [SerializeField, Min(0f)] private float _accelerationDuration = 0.75f;
        [SerializeField, Min(0f)] private float _hideDuration = 0.2f;
        [SerializeField, Min(0.1f)] private float _maxTravelDistance = 50f;

        public float CollectedSize => _collectedSize;
        public float Radius => _radius;
        public float CurrentBulletRadius => _radius * _collectedSize;
        
        private float _collectedSize;
        private readonly Collider[] _overlapBuffer = new Collider[OverlapBufferSize];
        private Tween _launchTween;
        private Tween _hideTween;
        private IExplosionEffectFactory _explosionEffectFactory;
        private Vector3 _launchPosition;
        private bool _isLaunched;
        private bool _isHiding;

        [Inject]
        private void Construct(IExplosionEffectFactory explosionEffectFactory) =>
            _explosionEffectFactory = explosionEffectFactory;

        private void Awake()
        {
            UpdateVisuals();
        }

        private void OnValidate()
        {
            UpdateVisuals();
        }

        private void Update()
        {
            if (!Application.isPlaying || !_isLaunched || _isHiding)
            {
                return;
            }

            if (Vector3.Distance(_launchPosition, transform.position) >= _maxTravelDistance)
            {
                StopAndHide(true);
            }
        }

        public void Feed(float size)
        {
            if (size <= 0f)
            {
                return;
            }

            _collectedSize += size;
            UpdateVisuals();
        }

        public void Launch()
        {
            if (_rigidbody == null || _launchTween != null)
            {
                return;
            }

            Vector3 launchDirection = transform.forward;
            Vector3 pullbackPosition = _rigidbody.position - launchDirection * _pullbackDistance;
            _launchPosition = transform.position;
            _isLaunched = true;

            _rigidbody.isKinematic = true;
            _launchTween = DOTween.Sequence()
                .Append(_rigidbody.DOMove(pullbackPosition, _pullbackDuration)
                    .SetEase(Ease.OutQuad))
                .AppendCallback(() => _rigidbody.isKinematic = false)
                .Append(DOTween.To(
                        () => 0f,
                        speed => _rigidbody.linearVelocity = launchDirection * speed,
                        _launchSpeed,
                        _accelerationDuration)
                    .SetEase(Ease.InQuad))
                .OnComplete(() =>
                {
                    _launchTween = null;
                    _rigidbody.linearVelocity = launchDirection * _launchSpeed;
                });
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Enemy>() == null)
            {
                return;
            }

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                CurrentBulletRadius,
                _overlapBuffer);

            for (int i = 0; i < hitCount; i++)
            {
                if (_overlapBuffer[i].TryGetComponent(out Enemy enemy))
                {
                    enemy.Infect();
                }
            }

            StopAndHide(false);
        }

        private void OnDestroy()
        {
            _launchTween?.Kill();
            _hideTween?.Kill();
        }

        private void StopAndHide(bool missed)
        {
            if (_isHiding)
            {
                return;
            }

            _isHiding = true;
            _isLaunched = false;
            _explosionEffectFactory.Spawn(transform.position);

            _launchTween?.Kill();
            _launchTween = null;

            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.isKinematic = true;

            if (_collider != null)
            {
                _collider.enabled = false;
            }

            if (_bulletRadius != null)
            {
                _bulletRadius.SetRadius(0f);
            }

            _hideTween?.Kill();
            Vector3 currentScale = transform.localScale;
            _hideTween = DOTween.Sequence()
                .Append(transform.DOScale(currentScale * 1.15f, _hideDuration * 0.4f)
                    .SetEase(Ease.OutBack))
                .Append(transform.DOScale(Vector3.zero, _hideDuration * 0.6f)
                    .SetEase(Ease.InBack))
                .OnComplete(() =>
                {
                    _hideTween = null;
                    if (missed)
                    {
                        ResolutionMissed?.Invoke();
                    }
                    else
                    {
                        ResolutionFinished?.Invoke();
                    }

                    gameObject.SetActive(false);
                });
        }

        private void UpdateVisuals()
        {
            transform.localScale = Vector3.one * (_baseBulletScale + _collectedSize);

            if (_bulletRadius != null)
            {
                _bulletRadius.SetRadius(CurrentBulletRadius);
            }
        }
    }
}
