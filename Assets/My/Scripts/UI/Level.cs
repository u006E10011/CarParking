using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project
{
    public class Level : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private void OnEnable() => EventBus.Instance.OnWinner += UpLevel;
        private void OnDisable() => EventBus.Instance.OnWinner -= UpLevel;

        private void Start()
        {
            _text.text = (SceneManager.GetActiveScene().buildIndex - OffsetScene.OFFSET_VIEW).ToString();
        }

        private void UpLevel()
        {
            var index = SceneManager.GetActiveScene().buildIndex - OffsetScene.OFFSET_LOGICK;

            if (YTools.SaveSystem.Data.TimeOfPassege[index] < .1f)
            {
                YTools.SaveSystem.Data.PassedLevel[index] = true;
                YTools.SaveSystem.Data.UnlockedLevel[index + 1] = true;
            }

            Leaderboard.MaxPassedLevel();

            EventBus.Instance.OnSetTheTimeOfPassed?.Invoke(index);
        }
    }
}