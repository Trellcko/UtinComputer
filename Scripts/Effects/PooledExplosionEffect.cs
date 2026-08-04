using UnityEngine;

namespace Trell.TestTaks.Effects
{
    public sealed class PooledExplosionEffect : MonoBehaviour
    {
        private ParticleSystem[] _particles;
        private ExplosionEffectFactory _owner;
        private bool _isPlaying;

        public void Initialize(ExplosionEffectFactory owner)
        {
            _owner = owner;
            _particles = GetComponentsInChildren<ParticleSystem>(true);
        }

        public void Play(Vector3 position)
        {
            transform.SetPositionAndRotation(position, Quaternion.identity);
            gameObject.SetActive(true);

            foreach (ParticleSystem particles in _particles)
            {
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            foreach (ParticleSystem particles in _particles)
            {
                particles.Play(false);
            }

            _isPlaying = true;
        }

        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }

            foreach (ParticleSystem particles in _particles)
            {
                if (particles.IsAlive(true))
                {
                    return;
                }
            }

            _isPlaying = false;
            _owner?.Return(this);
        }
    }
}
