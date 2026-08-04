using System;
using System.Collections.Generic;
using UnityEngine;

namespace Trell.TestTaks.Effects
{
    public sealed class ExplosionEffectFactory : IExplosionEffectFactory, IDisposable
    {
        private const int InitialPoolSize = 8;
        private readonly Stack<PooledExplosionEffect> _available = new();
        private readonly Transform _poolRoot;
        private readonly GameObject _effectPrefab;

        public ExplosionEffectFactory(GameObject effectPrefab)
        {
            _effectPrefab = effectPrefab;
            GameObject root = new("Explosion Effects Pool");
            _poolRoot = root.transform;

            if (_effectPrefab == null)
            {
                Debug.LogError("Explosion Effect Prefab is not assigned in ProjectInstaller.");
                return;
            }

            for (int i = 0; i < InitialPoolSize; i++)
            {
                _available.Push(CreateEffect());
            }
        }

        public void Spawn(Vector3 position)
        {
            if (_effectPrefab == null)
            {
                return;
            }

            PooledExplosionEffect effect = _available.Count > 0
                ? _available.Pop()
                : CreateEffect();
            effect.Play(position);
        }

        public void Return(PooledExplosionEffect effect)
        {
            if (effect == null || !effect.gameObject.activeSelf)
            {
                return;
            }

            effect.gameObject.SetActive(false);
            effect.transform.SetParent(_poolRoot, false);
            _available.Push(effect);
        }

        public void Dispose()
        {
            if (_poolRoot != null)
            {
                UnityEngine.Object.Destroy(_poolRoot.gameObject);
            }
        }

        private PooledExplosionEffect CreateEffect()
        {
            GameObject effectObject = UnityEngine.Object.Instantiate(
                _effectPrefab,
                _poolRoot);
            effectObject.name = $"{_effectPrefab.name} (Pooled)";

            PooledExplosionEffect effect =
                effectObject.GetComponent<PooledExplosionEffect>() ??
                effectObject.AddComponent<PooledExplosionEffect>();
            effect.Initialize(this);
            effectObject.SetActive(false);
            return effect;
        }
    }
}
