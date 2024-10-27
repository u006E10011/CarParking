using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class SettingsMenu : MonoBehaviour
    {
        private const string URL = "https://t.me/u8bitinc";

        [SerializeField] private Slider _soundSlider;
        [SerializeField] private Toggle _toggleSound;

        [SerializeField, Space(10)] private Button _telegramButton;

        [SerializeField, Space(10)] private Button _ru;
        [SerializeField] private Button _en;
        [SerializeField] private Button _tr;

        [Space(10)] public AnimationMenu Animation;

        private void OnEnable()
        {
            _soundSlider.onValueChanged.AddListener(VolumeChange);
            _toggleSound.onValueChanged.AddListener(ToggleSound);

            _telegramButton.onClick.AddListener(Telegram);

            _ru.onClick.AddListener(RU);
            _en.onClick.AddListener(EN);
            _tr.onClick.AddListener(TR);

            GetData();
    }

        private void OnDisable()
        {
            _soundSlider.onValueChanged.RemoveListener(VolumeChange);
            _toggleSound.onValueChanged.RemoveListener(ToggleSound);

            _telegramButton.onClick.RemoveListener(Telegram);

            _ru.onClick.RemoveListener(RU);
            _en.onClick.RemoveListener(EN);
            _tr.onClick.RemoveListener(TR);
        }

        private void GetData()
        {
            VolumeChange(SaveSystem.GetFloat(Key.SOUND_VOLUME, 1));
            ToggleSound(SaveSystem.GetInt(Key.SOUND_ENABLED, 1) == 1);
        }

        public void Open() => Animation.Open();
        public void Close() => Animation.Close();

        private void VolumeChange(float volume)
        {
            BackgroundSound.Instance.VolumeChange(_soundSlider, volume);
            SaveSystem.Save(Key.SOUND_VOLUME, volume);

            _soundSlider.value = volume;
        }

        private void ToggleSound(bool value)
        {
            BackgroundSound.Instance.ToggleSound(value);
            SaveSystem.Save(Key.SOUND_ENABLED, value ? 1 : 0);

            _toggleSound.isOn = value;
        }

        private void Telegram() => Application.OpenURL(URL);

        private void RU() => Language.Select(LanguageType.RU);
        private void EN() => Language.Select(LanguageType.EN);
        private void TR() => Language.Select(LanguageType.TR);
    }
}