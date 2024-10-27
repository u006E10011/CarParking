using UnityEngine;

using static Project.PlayerInput;

namespace Project
{
    public class LinesDrawer : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private AudioSource _audioSource;

        private Line _currentLine;
        private Route _currentRoute;
        private RaycastDetection _detection;

        private bool _isActive = true;
        private bool _isWin;

        private void Awake()
        {
            _detection = new(_camera);
            _audioSource.clip = LoaderConfig.SoundConfig.LineDraw;
        }

        private void OnEnable()
        {
            OnMouseDown += OnMouseDownHandler;
            OnMouseMove += OnMouseMoveHandler;
            OnMouseUp += OnMouseUpHandler;

            EventBus.Instance.OnIsActiveLineDrawer += IsActive;
            EventBus.Instance.OnWinner += Win;
        }

        private void OnDisable()
        {
            OnMouseDown -= OnMouseDownHandler;
            OnMouseMove -= OnMouseMoveHandler;
            OnMouseUp -= OnMouseUpHandler;

            EventBus.Instance.OnIsActiveLineDrawer -= IsActive;
            EventBus.Instance.OnWinner -= Win;
        }

        private void OnMouseDownHandler()
        {
            if (!_isActive)
                return;

            ContactInfo contactInfo = _detection.RayCast();

            if (contactInfo.Contacted)
            {
                EventBus.Instance.OnLineIgnoreColliderOnDraw?.Invoke(true);

                bool isCar = contactInfo.Collider.TryGetComponent(out Car car);

                if (isCar && car.Route.IsActive)
                {
                    _currentRoute = car.Route;
                    _currentLine = _currentRoute.Line;
                    _currentLine.Activate();
                }
            }
        }

        private void OnMouseMoveHandler()
        {
            if (!_isActive)
                return;

            if (_currentRoute)
            {
                ContactInfo contactInfo = _detection.RayCast();

                if (contactInfo.Contacted == true)
                {
                    SoundPlay();

                    Vector3 newPoint = contactInfo.Point;
                    _currentLine.AddPoint(newPoint);

                    bool isParking = contactInfo.Collider.TryGetComponent(out Parking parking);

                    if (isParking)
                    {
                        Route parkingRoute = parking.Route;

                        if (parkingRoute == _currentRoute)
                            _currentLine.AddPoint(contactInfo.Transform.position);
                        else
                            _currentLine.Clear();

                        OnMouseUpHandler();
                    }

                }
                else
                    _currentLine.Clear();
            }

        }

        private void OnMouseUpHandler()
        {
            if (_currentRoute)
            {
                ContactInfo contactInfo = _detection.RayCast();

                if (contactInfo.Contacted)
                {
                    bool isParking = contactInfo.Collider.TryGetComponent(out Parking parking);

                    if (_currentLine.Point.Count < 2 || !isParking)
                        _currentLine.Clear();
                    else
                    {
                        EventBus.Instance.OnParkingLikedToLine?.Invoke(_currentRoute, _currentLine.Point);
                        _currentRoute.Deactivate();
                    }
                }
            }

            ResetDrawer();
            SoundStop();

            if(!_isWin)
                EventBus.Instance.OnLineIgnoreColliderOnDraw?.Invoke(false);
        }

        private void ResetDrawer()
        {
            _currentLine = null;
            _currentRoute = null;
        }

        private void SoundPlay()
        {
            if (!_audioSource.isPlaying)
                _audioSource.Play();
        }

        private void SoundStop() => _audioSource.Stop();

        private void IsActive(bool isActive) => _isActive = isActive;
        private void Win() => _isWin = true;
    }
}