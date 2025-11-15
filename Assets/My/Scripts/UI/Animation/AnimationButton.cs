using UnityEngine;
using UnityEngine.UI;

namespace Project
{
    public class AnimationButton : MonoBehaviour
    {
        [SerializeField] private float _targetDuration = 0.1f;
        [SerializeField] private float _endDuration = 0.1f;
        [SerializeField] private float _interval;

        [SerializeField] private bool _isRevert = true;

        [SerializeField, Space(10)] private Vector3 _targetValue = new(1.1f, 1.1f, 1.1f);
        [SerializeField] private Vector3 _endValue = new(1, 1, 1);

        [SerializeField, Space(10)] private Button _button;
        private RectTransform _rectTransform;

        public void Awake()
        {
            _button = _button != null ? _button : GetComponent<Button>();
            _rectTransform = _button.GetComponent<RectTransform>();
        }

        private void OnEnable() => _button.onClick.AddListener(Animation);
        private void OnDisable() => _button.onClick.RemoveListener(Animation);

        private void Animation()
        {
            if (_isRevert)
                AnimationUI.ButtonClickToRevert(_rectTransform, _targetValue, _endValue, _targetDuration, _endDuration, _interval);
            else
                AnimationUI.ButtonClick(_rectTransform, _targetValue, _targetDuration);
        }
    }
}