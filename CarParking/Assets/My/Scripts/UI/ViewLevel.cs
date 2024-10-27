using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Project
{
    public class ViewLevel : MonoBehaviour
    {
        [SerializeField] private Image _iconLock;
        [SerializeField] private Image _iconBody;

        [SerializeField, Space(10)] private Button _loadLevelButton;
        [SerializeField] private Button _adsButton;

        [SerializeField, Space(10)] private TMP_Text _numberLevel;
        [SerializeField] private TMP_Text _playtimeText;

        private int _index;

        private void OnEnable()
        {
            _loadLevelButton.onClick.AddListener(Load);
            _adsButton.onClick.AddListener(ViewAds);

            YandexGame.GetDataEvent += UpdateState;
            EventBus.Instance.OnUpdateLevelState += UpdateState;
        }
        private void OnDisable()
        {
            _loadLevelButton.onClick.RemoveListener(Load);
            _adsButton.onClick.RemoveListener(ViewAds);

            YandexGame.GetDataEvent -= UpdateState;
            EventBus.Instance.OnUpdateLevelState -= UpdateState;
        }

        private void Start() => UpdateState();

        private void UpdateState()
        {
            _index = transform.GetSiblingIndex();

            if (_index >= YandexGame.savesData.PassedLevel.Count)
                return;

            UnLock();
            View();
        }
  

        private void UnLock()
        {
            var levels = YandexGame.savesData.PassedLevel;
            var index = 0;

            if (levels[^1] != true)
                index = levels.FindIndex(p => p == false);
            else
                index = levels.Count - 1;

            var passed = _index <= index;
            var noPassed = _index > index + 1;

            _loadLevelButton.enabled = passed;
            _adsButton.gameObject.SetActive((_index == index + 1));

            _iconBody.enabled = !passed;
            _iconLock.gameObject.SetActive(noPassed);
            _playtimeText.enabled = passed;

        }

        private void View()
        {
            _numberLevel.text = (_index + OffsetScene.OFFSET_VIEW).ToString();
            _playtimeText.text = Format.Time(YandexGame.savesData.TimeOfPassege[_index]);
        }

        private void ViewAds() => YandexGame.RewVideoShow(RewardAds.SKIP_LEVEL);

        private async void Load() => await SceneLoader.LoadAsync(_index + OffsetScene.OFFSET_LOGICK);
    }
}