using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    [SelectionBase]
    public class Car : MonoBehaviour, IDamagbe, ILineIgnoreColliderOnDraw
    {
        private const int OBSTACLE_LAYER = 6;
        private const int WATER_LAYER = 7;

        [field: SerializeField] public ParticleSystem Smoke { get; private set; }
        [field: SerializeField, Space(10)] public Transform Bottom { get; private set; }
        [field: SerializeField] public Route Route { get; private set; }

        [SerializeField] private CarSoundController _carSoundController;

        [SerializeField, Space(10)] private Rigidbody _rb;
        [SerializeField] private List<Collider> _collider;

        private bool _isDead;
        private bool _isFirstImmersionInWater = true;

        [Space(10)]
        public CarAnimation Animation;

        private void Awake() => Animation.Init(_rb);

        private void OnEnable()
        {
            EventBus.Instance.OnNextLevel += WinnerAnimation;
            EventBus.Instance.OnLineIgnoreColliderOnDraw += LineIgnoreColliderOnDraw;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnNextLevel -= WinnerAnimation;
            EventBus.Instance.OnLineIgnoreColliderOnDraw -= LineIgnoreColliderOnDraw;

            Animation.StopAllAnimation();
        }

        private void Start()
        {
            Animation.SetScale(true);
            Animation.Motor();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == WATER_LAYER && _isFirstImmersionInWater)
            {
                _isFirstImmersionInWater = false;

                _carSoundController.ImmersionInWater();
                Animation.StopAllAnimation();
            }
        }

        private async void OnCollisionEnter(Collision collision)
        {
            var v = collision.gameObject.layer == OBSTACLE_LAYER || collision.gameObject.TryGetComponent(out IDamagbe obstacle);

            if (v)
                _carSoundController.ConflictOther();

            if (v && !_isDead)
            {
                Collision(collision);

                EventBus.Instance.OnLineIgnoreColliderOnDraw?.Invoke(false);

                await SceneLoader.LoadAsync(Scene.Current, LoaderConfig.DelayLoadSceneConfig.DelayToGameOver);
            }
        }

        private void Collision(Collision collision)
        {
            _isDead = true;

            Animation.StopAllAnimation();
            _carSoundController.ConflictCar();

            Vector3 hitPoint = collision.contacts[0].point;
            AddExplosionForce(hitPoint);
        }

        private void AddExplosionForce(Vector3 point)
        {
            var force = LoaderConfig.ExplosionConfig.Force;
            var radius = LoaderConfig.ExplosionConfig.Radius;
            var forcePosition = LoaderConfig.ExplosionConfig.UpForceToss;

            Smoke.Play();

            _rb.AddExplosionForce(force, point, radius);
            _rb.AddForceAtPosition(Vector3.up * forcePosition, point, ForceMode.Impulse);

            _rb.AddTorque(new Vector3
            {
                x = GetRandomAngle(),
                y = GetRandomAngle(),
                z = GetRandomAngle(),
            });
        }

        private float GetRandomAngle()
        {
            var angle = LoaderConfig.ExplosionConfig.Angle;
            var random = Random.value;

            return random > 0.5f ? angle : -angle;
        }

        private void WinnerAnimation() => Animation.SetScale(false);

        public void LineIgnoreColliderOnDraw(bool enable)
        {
            _collider.ForEach(p => p.enabled = !enable);
            _rb.isKinematic = enable;
        }

        public void PlaySoundParking() => _carSoundController.Parking();
    }
}

