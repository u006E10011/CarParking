using DG.Tweening;
using UnityEngine;

namespace Project
{
    [System.Serializable]
    public class CarAnimation
    {
        [Header("Dance")]
        [SerializeField] private float _danceValue = .1f;
        [SerializeField] private float _danceDuration = .1f;

        [Header("Move")]
        [SerializeField] private float _duarationMultiplier = .1f;
        [SerializeField] private float _lootAhead = .01f;
        [SerializeField] private float _positonMoveY = -0.05f;

        [Header("StartGame")]
        [SerializeField] private float _durationStartGame;
        [SerializeField] private Vector3 _scaleStartGame;

        [Header("EndGame")]
        [SerializeField] private float _delayStartEndAnimation;
        [SerializeField] private float _durationEndGame;
        [SerializeField] private Vector3 _scaleEndGame;

        [Header("Jump")]
        [SerializeField] private float _positionY;
        [SerializeField] private float _durationJump;
        [SerializeField] private float _jumpPower;

        [SerializeField, Space(10)] private Transform _body;

        private Rigidbody _rb;
        private Vector3 _bodyStartPosition;

        public void Init(Rigidbody rb)
        {
            _rb = rb;

            _body.transform.localScale = Vector3.zero;
            _bodyStartPosition = _body.transform.localPosition;
        }

        public void SetScale(bool isIncrease)
        {
            var countJump = 1;
            var delay = isIncrease ? 0 : _delayStartEndAnimation;
            var scale = isIncrease ? _scaleStartGame : _scaleEndGame;
            var duration = isIncrease ? _durationStartGame : _durationEndGame;

            DOVirtual.DelayedCall(delay, () =>
            {
                _body.DOLocalJump(new Vector3
                {
                    x = _body.localPosition.x,
                    y = _positionY,
                    z = _body.localPosition.z,
                },
                _jumpPower,
                countJump,
                _durationJump);

                _body.DOScale(scale, duration);
            });
        }

        public void Motor()
        {
            _body.DOLocalMoveY(_body.transform.localPosition.y + _danceValue, _danceDuration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.Linear);
        }

        public void Move(Vector3[] path)
        {
            for (int i = 0; i < path.Length; i++)
                path[i].y = _positonMoveY;

            _rb.DOLocalPath(path, _duarationMultiplier * path.Length, PathType.Linear)
                .SetLookAt(_lootAhead, true)
                .SetEase(Ease.Linear);
        }

        public void StopAllAnimation()
        {
            StopDancingAnimation();
            _rb.DOKill(false);
        }

        public void StopDancingAnimation()
        {
            _body.localPosition = _bodyStartPosition;
            _body.DOKill(true);
        }
    }
}
