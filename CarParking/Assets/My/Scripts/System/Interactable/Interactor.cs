using UnityEngine;

namespace Project
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private LayerMask _layer;
        [SerializeField] private float _maxDistance;

        [SerializeField] private Camera _camera;
        private Ray _ray;
        private bool _isEnable = true;

        private void Start() => _camera = Camera.main;

        private void OnEnable() => EventBus.Instance.OnPlaying += Switch;
        private void OnDisable() => EventBus.Instance.OnPlaying -= Switch;

        private void Update() => Interactable();

        private void Interactable()
        {
            if (_isEnable)
            {
                _ray = _camera.ScreenPointToRay(Input.mousePosition);

                var ray = Physics.Raycast(_ray, out RaycastHit hit, _maxDistance, _layer);

                if (ray && Input.GetMouseButtonDown(0))
                {
                    if (hit.collider.gameObject.TryGetComponent<IInteractable>(out var interectable))
                        interectable.Interactable();
                }
            }
        }

        private void Switch(bool isEnable) => _isEnable = isEnable;
    }
}