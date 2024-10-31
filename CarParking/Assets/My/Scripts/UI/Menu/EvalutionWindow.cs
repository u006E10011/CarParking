using UnityEngine;
using System.Linq;
using YG;
using UnityEngine.UI;

namespace Project
{
    public class EvalutionWindow : MonoBehaviour
    {
        [SerializeField] private Button _exitButton;
        [SerializeField] private Button _evaluateButton;

        [SerializeField, Space(5)] private Image _panel;

        [SerializeField, Space(10)] private Translate _allTimeOfPassege;
        [SerializeField] private Translate _countLevel;
        [SerializeField] private Translate _passedLevel;
        [SerializeField] private Translate _missedLevels;

        private SavesYG _data;

        [Space(10)] public AnimationMenu Animation;

        private void OnEnable()
        {
            EventBus.Instance.OnShowEnableEvaluationWindow += ShowEnableWindow;
            _evaluateButton.onClick.AddListener(InvokeEvalitionWindow);
        }

        private void OnDisable()
        {
            EventBus.Instance.OnShowEnableEvaluationWindow -= ShowEnableWindow;
            _evaluateButton.onClick.RemoveListener(InvokeEvalitionWindow);
        }

        private void Start()
        {
            _data = YandexGame.savesData;

            ShowEnableWindow();
        }

        private void ShowEnableWindow()
        {
            ShowAllUnlockedLevel();

            if (YandexGame.savesData.AllUnlockedLevel && !YandexGame.savesData.IsRewiedEvaluationWindow)
                OpenWindow();
        }

        private void OpenWindow()
        {
            Animation.Open();
            ViewText();

            _exitButton.gameObject.Activate();
            _data.IsRewiedEvaluationWindow = true;
            _panel.enabled = true;

            YandexGame.SaveProgress();
        }
        public void CloseWindow() => Animation.Close();

        private void ViewText()
        {
            float result = 0;
            var passedLevel = _data.PassedLevel.Count(print => print == true);
            YandexGame.savesData.TimeOfPassege.ForEach(p => result += p);

            _allTimeOfPassege.Replace(": " + Format.Time(result, milliseconds: true, enableSuffix: true));
            _countLevel.Replace($": {_data.PassedLevel.Count}");
            _passedLevel.Replace($": {passedLevel}");
            _missedLevels.Replace($": {_data.PassedLevel.Count - passedLevel}");
        }

        private void InvokeEvalitionWindow()
        {
            if(YandexGame.EnvironmentData.reviewCanShow)
                YandexGame.ReviewShow(true);
        }

        private void ShowAllUnlockedLevel()
        {
            YandexGame.savesData.AllUnlockedLevel = YandexGame.savesData.UnlockedLevel.All(p => p == true);
            YandexGame.SaveProgress();
        }
    }
}