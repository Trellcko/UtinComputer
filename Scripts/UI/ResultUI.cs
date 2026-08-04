using TMPro;
using Trell.TestTaks.Core;
using UnityEngine;
using Zenject;

namespace Trell.TestTaks.UI
{
    public sealed class ResultUI : MonoBehaviour
    {
        [SerializeField] private GameObject _textBox;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private string _winText = "YOU WIN";
        [SerializeField] private string _loseText = "YOU LOSE";

        private IGameBehaviour _gameBehaviour;
        private bool _isSubscribed;

        [Inject]
        private void Construct(IGameBehaviour gameBehaviour)
        {
            _gameBehaviour = gameBehaviour;
            Subscribe();
        }

        private void Awake()
        {
            if (_textBox != null)
            {
                _textBox.SetActive(false);
            }
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void OnStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Win:
                    Show(_winText);
                    break;
                case GameState.Lose:
                    Show(_loseText);
                    break;
            }
        }

        private void Show(string message)
        {
            if (_resultText != null)
            {
                _resultText.text = message;
            }

            if (_textBox != null)
            {
                _textBox.SetActive(true);
            }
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
