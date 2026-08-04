using System.Collections;
using Trell.TestTaks.Core;
using Trell.TestTaks.Gameplay.Bullets;
using Trell.TestTaks.Gameplay.Enemies;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.Gameplay.Player
{
    public sealed class ShotResolutionTracker : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _resolutionDelay = 0.5f;

        private IGameBehaviour _gameBehaviour;
        private int _infectedEnemyCount;
        private bool _bulletFinished;
        private Coroutine _finishRoutine;

        [Inject]
        private void Construct(IGameBehaviour gameBehaviour) => _gameBehaviour = gameBehaviour;

        private void OnEnable()
        {
            Bullet.ResolutionFinished += OnBulletFinished;
            Bullet.ResolutionMissed += OnBulletMissed;
            Enemy.InfectionStarted += OnInfectionStarted;
            Enemy.InfectionFinished += OnInfectionFinished;
        }

        private void OnDisable()
        {
            Bullet.ResolutionFinished -= OnBulletFinished;
            Bullet.ResolutionMissed -= OnBulletMissed;
            Enemy.InfectionStarted -= OnInfectionStarted;
            Enemy.InfectionFinished -= OnInfectionFinished;
        }

        private void OnBulletFinished()
        {
            _bulletFinished = true;
            TrySchedulePlayerTurn();
        }

        private void OnBulletMissed()
        {
            _bulletFinished = false;
            CancelFinishRoutine();

            if (_gameBehaviour.CurrentState == GameState.ShootResolving)
            {
                _gameBehaviour.SetState(GameState.PlayerTurn);
            }
        }

        private void OnInfectionStarted()
        {
            _infectedEnemyCount++;
            CancelFinishRoutine();
        }

        private void OnInfectionFinished()
        {
            _infectedEnemyCount = Mathf.Max(0, _infectedEnemyCount - 1);
            TrySchedulePlayerTurn();
        }

        private void TrySchedulePlayerTurn()
        {
            if (!_bulletFinished || _infectedEnemyCount != 0 || _finishRoutine != null)
            {
                return;
            }

            _finishRoutine = StartCoroutine(FinishAfterDelay());
        }

        private IEnumerator FinishAfterDelay()
        {
            yield return new WaitForSeconds(_resolutionDelay);
            _finishRoutine = null;

            if (_bulletFinished && _infectedEnemyCount == 0 &&
                _gameBehaviour.CurrentState == GameState.ShootResolving)
            {
                _bulletFinished = false;
                _gameBehaviour.SetState(GameState.PlayerMoving);
            }
        }

        private void CancelFinishRoutine()
        {
            if (_finishRoutine == null) return;
            StopCoroutine(_finishRoutine);
            _finishRoutine = null;
        }
    }
}
