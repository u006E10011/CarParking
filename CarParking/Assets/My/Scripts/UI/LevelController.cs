using System.Linq;
using UnityEngine;
using YG;

namespace Project
{
    public class LevelController : MonoBehaviour
    {
        private void OnEnable() => EventBus.Instance.OnSkipLevel += SkipLevel;
        private void OnDisable() => EventBus.Instance.OnSkipLevel -= SkipLevel;

        private void SkipLevel()
        {
            var passedLevel = YandexGame.savesData.UnlockedLevel;
            var index = 0;

            if (passedLevel[^1] != true)
                index = passedLevel.FindIndex(p => p == false);
            else
                index = passedLevel.Count - 1;

            passedLevel[index] = true;

            EventBus.Instance.OnShowEnableEvaluationWindow?.Invoke();

            ShowAllUnlockedLevel();
            EventBus.Instance.OnUpdateLevelState?.Invoke();
        }

        private void ShowAllUnlockedLevel()
        {
            YandexGame.savesData.AllUnlockedLevel = YandexGame.savesData.UnlockedLevel.All(p => p == true);
            YandexGame.SaveProgress();
        }
    }
}