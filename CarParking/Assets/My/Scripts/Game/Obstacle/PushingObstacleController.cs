using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project
{
    public class PushingObstacleController : MonoBehaviour
    {
        [SerializeField] private float _upPostionY;
        [SerializeField] private float _downPostionY;

        [SerializeField, Space(10)] private float _upDuration;
        [SerializeField] private float _downDuration;

        [SerializeField, Space(10)] private Transform _firstObstacle;
        [SerializeField] private Transform _secondObstacle;

        private bool _switch;

        private List<PushingObstacle> _pushingObstacles = new();

        private void Awake() => _pushingObstacles = GetComponentsInChildren<PushingObstacle>().ToList();

        public void Init(bool isStartActivate, Transform target)
        {
            var position = isStartActivate ? _upPostionY : _downPostionY;
            Animation(target, position, 0);

            _switch = !transform.GetComponentInChildren<Collider>().enabled;
        }

        public void Move()
        {
            if (_switch)
            {
                Animation(_firstObstacle, _upPostionY, _upDuration);
                Animation(_secondObstacle, _downPostionY, _downDuration);
            }
            else
            {
                Animation(_firstObstacle, _downPostionY, _downDuration);
                Animation(_secondObstacle, _upPostionY, _upDuration);
            }

            _pushingObstacles.ForEach(p => p.SetActiveCollider());

            _switch = !_switch;
        }


        private void Animation(Transform obstacle, float endValue, float duration)
        {
            obstacle.DOLocalMoveY(endValue, duration).SetEase(Ease.Linear);
        }

        private void OnDisable()
        {
            _firstObstacle.DOKill(true);
            _secondObstacle.DOKill(true);
        }
    }
}