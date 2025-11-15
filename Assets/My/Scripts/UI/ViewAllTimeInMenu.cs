using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

namespace Project
{
    public class ViewAllTimeInMenu : MonoBehaviour
    {
        [SerializeField] private Translate _currentTime;
        [SerializeField] private Translate _recordTime;

        public void View()
        {
            var currentTime = Format.Time(EventBus.Instance.OnGetPlaytime?.Invoke() ?? default, milliseconds: true);

            var index = SceneManager.GetActiveScene().buildIndex - OffsetScene.OFFSET_LOGICK;
            var record = YandexGame.savesData.TimeOfPassege[index];

            _currentTime.Replace($": {currentTime}");
            _recordTime.Replace($": {Format.Time(record)}");
        }
    }
}