using DG.Tweening;
using UnityEngine;

namespace Project
{
    public class AnimationUI
    {
        public static void ButtonClick(RectTransform transform, Vector3 targetValue, float duration)
        {
            var tween = DOTween.Sequence()
                .Append(transform.DOScale(targetValue, duration));

            tween.SetLink(transform.gameObject);
        }

        public static void ButtonClickToRevert(RectTransform transform, Vector3 targetValue, Vector3 endValue, float targetDuration, float endDuration, float interval = 0)
        {
            var tween = DOTween.Sequence()
                .Append(transform.DOScale(targetValue, targetDuration))
                .AppendInterval(interval)
                .Append(transform.DOScale(endValue, endDuration));

            tween.SetLink(transform.gameObject);
        }

        public static void Menu(RectTransform transform, Vector3 targetValue, float duration, bool IsActive = true)
        {
            var tween = DOTween.Sequence()
               .AppendCallback(() => transform.gameObject.SetActive(IsActive))
               .Append(transform.DOScale(targetValue, duration));

            tween.SetLink(transform.gameObject);
        }

    }
}