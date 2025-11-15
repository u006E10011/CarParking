using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project
{
    public class TooltipController : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _tooltip;
        [SerializeField] private Translate _translate;

        [Space(10)] public AnimationMenu Animation;

        private void OnEnable() => _button.onClick.AddListener(Close);
        private void OnDisable() => _button.onClick.RemoveListener(Close);

        private void Start()
        {
            int index = SceneManager.GetActiveScene().buildIndex - OffsetScene.OFFSET_LOGICK;
            var config = LoaderConfig.TooltipConfig;

            for (int i = 0; i < config.Data.Count; i++)
            {
                if (config.Data[i].Index == index)
                {
                    Open(config, i);
                    return;
                }
            }
        }

        private void Open(TooltipConfig config, int index)
        {
            _tooltip.Activate();

            _translate.SetTranslateConfig(config.Data[index].Tooltip);
            _translate.Set();

            Animation.Open();

            Invoke(nameof(Close), config.DelayClose);
        }

        private void Close()
        {
            _tooltip.GetComponent<Image>().enabled = false;

            Animation.Close();
        }
    }
}