using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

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

            if (YandexGame.savesData.TimeOfPassege[index] == 0)
            {
                YandexGame.savesData.PassedLevel[index] = true;
                YandexGame.savesData.UnlockedLevel[index] = true;
            }

            Leaderboard.MaxPassedLevel(index);
        }
    }
}