using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class MenuBase : MonoBehaviour
    {
        [SerializeField] private ViewAllTimeInMenu _text;

        [SerializeField, Space(10)] private RectTransform _rect;
        [SerializeField] private Image _panel;
        [SerializeField] private CanvasGroup _canvasGroup;

        [Space(10)] public AnimationMenu Animation;

        private SoundConfig _config;

        private void Start()
        {
            _panel.enabled = false;
            _config = LoaderConfig.SoundConfig;
        }

        protected void Open()
        {
            Animation.Open();
            _text.View();

            _config.UISnapshot.TransitionTo(_config.Smoothing);
            EventBus.Instance.OnPlaying?.Invoke(false);
            EventBus.Instance.OnIsActiveLineDrawer?.Invoke(false);

            _panel.enabled = true;
        }

        protected void Close()
        {
            Animation.Close();

            _config.GameSnapshot.TransitionTo(_config.Smoothing);
            EventBus.Instance.OnPlaying?.Invoke(true);
            EventBus.Instance.OnIsActiveLineDrawer?.Invoke(true);
            EventBus.Instance.OnActivatePlaytimeText?.Invoke();

            _panel.enabled = false;
        }
    }
}