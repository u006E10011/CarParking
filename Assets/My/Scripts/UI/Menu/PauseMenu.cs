using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class PauseMenu : MenuBase
    {
        [SerializeField, Space(10)] private Button _activatePauseButton;

        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _continueButton;

        private void OnEnable()
        {
            _activatePauseButton.onClick.AddListener(Open);
            _mainMenuButton.onClick.AddListener(Close);
            _restartButton.onClick.AddListener(Close);
            _continueButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            _activatePauseButton.onClick.RemoveListener(Open);
            _mainMenuButton.onClick.RemoveListener(Close);
            _restartButton.onClick.RemoveListener(Close);
            _continueButton.onClick.RemoveListener(Close);

            Animation.Kill();
        }
    }
}