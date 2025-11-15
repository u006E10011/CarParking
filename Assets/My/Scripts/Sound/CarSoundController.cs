using UnityEngine;

namespace Project
{
    public class CarSoundController : MonoBehaviour
    {
        [SerializeField] private AudioSource _motor;
        [SerializeField] private AudioSource _other;

        private bool _playStartMotor;
        private bool _isFirstMove = true;

        private SoundConfig _config;

        private void Awake() => _config = LoaderConfig.SoundConfig;

        private void OnEnable() => EventBus.Instance.OnPlayMoveCarSound += Move;
        private void OnDisable() => EventBus.Instance.OnPlayMoveCarSound -= Move;

        private void Start()
        {
            _motor.clip = _config.Motor;
            _motor.Play();
        }

        private void Update()
        {
            if (!_motor.isPlaying && !_playStartMotor)
            {
                Idle();

                _playStartMotor = true;
                _motor.loop = true;
            }
        }

        public void ImmersionInWater() => SoundController.Instance.Play(_config.ImmersionInWater, .8f);

        public void ConflictCar()
        {
            _motor.mute = true;

            _other.PlayOneShot(_config.ConflictCar);
            _other.PlayOneShot(_config.LoudGlass);
        }
        public void ConflictOther()
        {
            _motor.mute = true;

            _other.PlayOneShot(_config.ConflictOther);
            _other.PlayOneShot(_config.QuietGlass);
        }

        public void Parking()
        {
            _motor.loop = false;
            _motor.clip = _config.Stop;
            _motor.Play();
        }

        private void Idle()
        {
            _motor.clip = !_playStartMotor ? _config.StartIdle : _config.Idle;
            _motor.Play();
        }

        private void Move()
        {
            _motor.clip = _isFirstMove ? _config.StartMove : _config.Move;
            _motor.Play();

            _isFirstMove = false;
        }
    }
}