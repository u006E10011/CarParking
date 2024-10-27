using UnityEngine;

namespace Project
{
    public class Parking : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [field: SerializeField] public Route Route { get; private set; }

        [SerializeField] private ParticleSystem _fx;
        [SerializeField] private Collider _collider;

        private bool _isParked;

        private void OnEnable() => EventBus.Instance.OnPlaying += IsActiveCollider;
        private void OnDisable() => EventBus.Instance.OnPlaying -= IsActiveCollider;

        public void SetColor(Color color) => _renderer.color = color;

        private void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent(out Car car))
            {
                if(car.Route == Route && !_isParked)
                {
                    _isParked = true;

                    EventBus.Instance.OnCarEntrisParking?.Invoke(Route);
                    car.LineIgnoreColliderOnDraw(true);

                    car.PlaySoundParking();
                    Effect();
                }
            }
        }

        private void Effect()
        {
            var colorType = transform.parent.GetComponentInChildren<SetColor>().LineRendererColorType();
            _fx.startColor = LoaderConfig.LineRendererMaterialsColorConfig.Color[(int)colorType];
            _fx.Play();
        }

        private void IsActiveCollider(bool isActive) => _collider.enabled = isActive;
    }
}