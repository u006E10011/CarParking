using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

            Language.OnTranslate += View;
            //YandexGame.GetDataEvent += UpdateState;
            EventBus.Instance.OnUpdateLevelState += UpdateState;
        }
        private void OnDisable()
        {
            _loadLevelButton.onClick.RemoveListener(Load);
            _adsButton.onClick.RemoveListener(ViewAds);

            Language.OnTranslate -= View;
            //YandexGame.GetDataEvent -= UpdateState;
            EventBus.Instance.OnUpdateLevelState -= UpdateState;
        }

        private void Start() => UpdateState();

        private void UpdateState()
        {
            _index = transform.GetSiblingIndex();

            if (_index >= YTools.SaveSystem.Data.UnlockedLevel.Count)
                return;

            Unlock();
            View();
        }


        private void Unlock()
        {
            var levels = YTools.SaveSystem.Data.UnlockedLevel;
            var index = 0;

            if (levels[^1] != true)
                index = levels.FindIndex(p => p == false);
            else
                index = levels.Count - 1;

            var passed = _index < index;
            var noPassed = _index > index;

            _loadLevelButton.enabled = passed || levels[^1];
            _adsButton.gameObject.SetActive(_index == index && !levels[^1]);

            _iconBody.enabled = !passed && !levels[^1];
            _iconLock.gameObject.SetActive(noPassed);
            _playtimeText.enabled = passed || levels[^1];
        }

        private void View()
        {
            _numberLevel.text = (_index + OffsetScene.OFFSET_VIEW).ToString();
            _playtimeText.text = Format.Time(YTools.SaveSystem.Data.TimeOfPassege[_index], milliseconds: true);
        }

        private void ViewAds()
        {
            //YandexGame.RewVideoShow(RewardAds.SKIP_LEVEL);
        }

        private async void Load() => await SceneLoader.LoadAsync(_index + OffsetScene.OFFSET_LOGICK);
    }
}