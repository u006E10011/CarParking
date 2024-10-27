using UnityEngine;

namespace Project
{
    public class PushingObstacle : MonoBehaviour, IInteractable, IDamagbe, ILineIgnoreColliderOnDraw
    {
        [SerializeField] private PushingObstacleController _contrller;
        [SerializeField] private bool _isStartActive;

        private Collider _collider;
        private bool _isActiveCollider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _collider.enabled = _isStartActive;

            _contrller.Init(_isStartActive, transform);
        }

        private void OnEnable() => EventBus.Instance.OnLineIgnoreColliderOnDraw += LineIgnoreColliderOnDraw;
        private void OnDisable() => EventBus.Instance.OnLineIgnoreColliderOnDraw -= LineIgnoreColliderOnDraw;

        public void Interactable()
        {
            _contrller.Move();
        }

        public void SetActiveCollider() => _collider.enabled = !_collider.enabled;

        public void LineIgnoreColliderOnDraw(bool enable)
        {
            if (enable)
            {
                if (_collider.enabled)
                    _isActiveCollider = true;

                _collider.enabled = false;
            }
            else
            {
                if(_isActiveCollider)
                    _collider.enabled = true;

                _isActiveCollider = false;
            }

        }
    }
}