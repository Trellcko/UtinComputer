using UnityEngine;
using Trell.TestTaks.Effects;
using Zenject;

namespace Trell.TestTaks.Core
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private GameObject _explosionEffectPrefab;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<GameBehaviour>()
                .AsSingle()
                .NonLazy();

            Container.BindInterfacesTo<InputHandler>()
                .AsSingle()
                .NonLazy();

            Container.BindInterfacesTo<ExplosionEffectFactory>()
                .AsSingle()
                .WithArguments(_explosionEffectPrefab)
                .NonLazy();
        }
    }
}
