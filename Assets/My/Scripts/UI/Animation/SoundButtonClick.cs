using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class SoundButtonClick : MonoBehaviour
    {
        [SerializeField] private Button _button;

         private void Awake() => _button = _button != null ? _button : GetComponent<Button>();

        private void Start() => _button.onClick.AddListener(Play);
        private void OnDestroy() => _button.onClick.RemoveListener(Play);

        private void Play() => SoundController.Instance.Play(LoaderConfig.SoundConfig.ButtonClick);
    }
}