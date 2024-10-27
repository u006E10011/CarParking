using UnityEngine;
using YG;

namespace Project
{
    public class LevelController : MonoBehaviour
    {
        private void OnEnable()
        {
            EventBus.Instance.OnSkipLevel += SkipLevel;

            YandexGame.SaveProgress();
        }
        private void OnDisable() => EventBus.Instance.OnSkipLevel -= SkipLevel;

        private void SkipLevel()
        {
            var passedLevel = YandexGame.savesData.PassedLevel;

            if (passedLevel[^1])
                return;

            var index = passedLevel.FindIndex(p => p == false);
            passedLevel[index] = true;

            EventBus.Instance.OnUpdateLevelState?.Invoke();

            YandexGame.SaveProgress();
        }
    }
}