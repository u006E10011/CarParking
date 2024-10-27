using DG.Tweening;
using UnityEngine;

namespace Project
{
    [System.Serializable]
    public class AnimationMenu
    {
        [Header("Alpha")]
        [SerializeField] private float _openDurationAlpha = .3f;
        [SerializeField] private float _closeDurationAlpha = .1f;

        [Header("Scale")]
        [SerializeField] private float _startDurationScale = 0.3f;
        [SerializeField] private float _closeDurationScale = 0.3f;
        [SerializeField] private float _startScale = 1;
        [SerializeField] private float _closeScale = 0;

        [SerializeField] private RectTransform _menu;
        [SerializeField] private CanvasGroup _canvasGroup;

#pragma warning disable UNT0008 
        public void Open()
        {
            _menu?.DOScale(_startScale, _startDurationScale);
            _canvasGroup?.DOFade(1, _openDurationAlpha);
        }

        public void Close()
        {
            _menu?.DOScale(_closeScale, _closeDurationScale);
            _canvasGroup?.DOFade(0, _closeDurationAlpha);
        }

        public void Kill()
        {
            _menu.DOKill(false);
            _canvasGroup.DOKill(false);
        }

    }
#pragma warning restore UNT0008
}