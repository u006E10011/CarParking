using UnityEngine;

namespace Project
{
    public class SetColor : MonoBehaviour
    {
        [SerializeField] private LineRendererConfig _config;

        [SerializeField, Space(10)] private bool _identical = true;

        [SerializeField, Space(5)] private LineRendererColorType _colorLineRenderer;
        [SerializeField] private LineRendererColorType _colorParking;

        [SerializeField, Space(5)] private Material _material;
        private Material _materialCopy;

        [SerializeField, Space(10)] private Car _car;
        [SerializeField] private Line _line;
        [SerializeField] private Parking _parking;

        public LineRendererColorType LineRendererColorType() => _colorLineRenderer;

        private void Start()
        {
            SetMaterial();
            Color();
        }

        private void SetMaterial()
        {
            if (_materialCopy == null)
                _materialCopy = new Material(_material);

            _line.SetMaterial(_materialCopy);
        }

        private void Color()
        {
            if (_identical)
                _colorParking = _colorLineRenderer;

            _line.SetColor(_config.Color[(int)_colorLineRenderer]);
            _parking.SetColor(_config.Color[(int)_colorParking]);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            SetMaterial();

            var e = _car && _line && _parking;

            if (!Application.isPlaying && e)
            {
                _line.SetPosition(0, _car.Bottom.transform.position);
                _line.SetPosition(1, _parking.transform.position);

                Color();
            }
        }
#endif
    }
}