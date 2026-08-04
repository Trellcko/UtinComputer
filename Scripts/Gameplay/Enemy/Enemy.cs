using System;
using DG.Tweening;
using Trell.TestTaks.Effects;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.Gameplay.Enemies
{
    public sealed class Enemy : MonoBehaviour
    {
        public static event Action InfectionStarted;
        public static event Action InfectionFinished;
        private const int OverlapBufferSize = 32;

        [SerializeField] private Renderer _renderer;
        [SerializeField, Min(0f)] private float _infectionRadius = 2f;
        [SerializeField, Min(0f)] private float _blinkDuration = 3f;
        [SerializeField, Min(0.01f)] private float _startBlinkInterval = 0.5f;
        [SerializeField, Min(0.01f)] private float _endBlinkInterval = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _squashScale = 0.85f;
        [SerializeField, Min(1f)] private float _expandScale = 1.15f;
        [SerializeField, Min(0f)] private float _pulseDuration = 0.15f;
        [SerializeField, Min(0f)] private float _hideDuration = 0.2f;
        [SerializeField] private Color _healthyColor = Color.green;
        [SerializeField] private Color _infectedColor = Color.red;

        public bool IsInfected { get; private set; }

        private readonly Collider[] _overlapBuffer = new Collider[OverlapBufferSize];
        private Material _runtimeMaterial;
        private Vector3 _initialScale;
        private Tween _infectionTween;
        private IExplosionEffectFactory _explosionEffectFactory;

        [Inject]
        private void Construct(IExplosionEffectFactory explosionEffectFactory) =>
            _explosionEffectFactory = explosionEffectFactory;

        private void Awake()
        {
            _initialScale = transform.localScale;

            if (_renderer != null)
            {
                _runtimeMaterial = _renderer.material;
                _runtimeMaterial.color = _healthyColor;
            }
        }

        public void Infect()
        {
            if (IsInfected)
            {
                return;
            }

            IsInfected = true;
            InfectionStarted?.Invoke();
            float elapsed = 0f;
            float previousElapsed = 0f;
            float blinkPhase = 0f;

            _infectionTween = DOTween.Sequence()
                .Append(DOTween.To(
                    () => elapsed,
                    value =>
                    {
                        elapsed = value;

                        if (_runtimeMaterial == null)
                        {
                            return;
                        }

                        float progress = _blinkDuration > 0f ? elapsed / _blinkDuration : 1f;
                        float interval = Mathf.Lerp(_startBlinkInterval, _endBlinkInterval, progress);
                        float elapsedDelta = Mathf.Max(0f, elapsed - previousElapsed);
                        previousElapsed = elapsed;
                        blinkPhase += elapsedDelta / interval;
                        float colorProgress = Mathf.PingPong(blinkPhase, 1f);
                        _runtimeMaterial.color = Color.Lerp(_healthyColor, _infectedColor, colorProgress);
                    },
                    _blinkDuration,
                    _blinkDuration).SetEase(Ease.Linear))
                .AppendCallback(() =>
                {
                    if (_runtimeMaterial != null)
                    {
                        _runtimeMaterial.color = _infectedColor;
                    }
                })
                .Append(transform.DOScale(_initialScale * _squashScale, _pulseDuration)
                    .SetEase(Ease.OutQuad))
                .Append(transform.DOScale(_initialScale * _expandScale, _pulseDuration)
                    .SetEase(Ease.OutBack))
                .AppendCallback(() =>
                {
                    _explosionEffectFactory.Spawn(transform.position);
                    SpreadInfection();
                })
                .Append(transform.DOScale(Vector3.zero, _hideDuration)
                    .SetEase(Ease.InBack))
                .OnComplete(() =>
                {
                    InfectionFinished?.Invoke();
                    gameObject.SetActive(false);
                });
        }

        private void SpreadInfection()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                _infectionRadius,
                _overlapBuffer);

            for (int i = 0; i < hitCount; i++)
            {
                Enemy enemy = _overlapBuffer[i].GetComponentInParent<Enemy>();

                if (enemy != null && !enemy.IsInfected)
                {
                    enemy.Infect();
                }
            }
        }

        private void OnDestroy()
        {
            _infectionTween?.Kill();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, _infectionRadius);
        }
    }
}
