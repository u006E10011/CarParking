using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class WinMenu : MenuBase
    {
        [SerializeField, Space(10)] private Button _nextLevelButton;

        private void OnEnable()
        {
            EventBus.Instance.OnWinner += Open;
            _nextLevelButton.onClick.AddListener(NextLevel);
        }

        private void OnDisable()
        {
            EventBus.Instance.OnWinner -= Open;
            _nextLevelButton.onClick.RemoveListener(NextLevel);

            Animation.Kill();
        }

        private async void NextLevel()
        {
            Close();

            EventBus.Instance.OnNextLevel?.Invoke();
            await SceneLoader.LoadNextSceneAsync(LoaderConfig.DelayLoadSceneConfig.DelayToWin);
        }
    }
}