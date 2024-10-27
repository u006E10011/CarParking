using DG.Tweening;
using UnityEngine;

namespace Project
{
    public class Barrier : MonoBehaviour, IObstacles, IInteractable
    {
        [SerializeField] private float _duration;
        [SerializeField] private Vector3 _rotate;

        [SerializeField, Space(5)] private RotateMode _rotateMode;

        private void Start() => Interactable();

        public void Interactable()
        {
            transform.DORotate(_rotate, _duration, _rotateMode)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.Linear);
        }

        private void OnDisable()
        {
            transform.DOKill(false);
        }
    }
}