using System.Linq;
using UnityEngine;

namespace Project
{
    public class LevelController : MonoBehaviour
    {
        private void OnEnable() => EventBus.Instance.OnSkipLevel += SkipLevel;
        private void OnDisable() => EventBus.Instance.OnSkipLevel -= SkipLevel;

        private void SkipLevel()
        {
            var passedLevel = YTools.SaveSystem.Data.UnlockedLevel;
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
            YTools.SaveSystem.Data.AllUnlockedLevel = YTools.SaveSystem.Data.UnlockedLevel.All(p => p == true);
            YTools.SaveSystem.Save();
        }
    }
}