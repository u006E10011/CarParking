using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    public class BuoyancyObject : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rb;
        [SerializeField] private List<Transform> _floaters;

        private bool _underWater;
        private int _floaterUnderWater;

        private BuoyancyConfig _config;

        private void Awake()
        {
            _rb = _rb != null ? _rb : GetComponentInParent<Rigidbody>();
            _config = LoaderConfig.BuoyancyConfig;
        }

        private void FixedUpdate()
        {
            _floaterUnderWater = 0;

            for (int i = 0; i < _floaters.Count; i++)
            {
                float difference = _floaters[i].position.y - _config.WaterHeight;

                if (difference < 0)
                {
                    float force = _config.FloatingPower * Mathf.Abs(difference);
                    _rb.AddForceAtPosition(Vector3.up * force, _floaters[i].position, ForceMode.Force);

                    _floaterUnderWater++;

                    if (!_underWater)
                    {
                        _underWater = true;
                        SwitchState(true);
                    }

                }
            }

            if (_underWater && _floaterUnderWater == 0)
            {
                _underWater = false;
                SwitchState(false);
            }
        }

        private void SwitchState(bool isUnderWater)
        {
            if (_underWater)
            {
                _rb.linearDamping = _config.UnderWaterDrag;
                _rb.angularDamping = _config.UnderWaterAngularDrag;
            }
            else
            {
                _rb.linearDamping = _config.AirDrag;
                _rb.angularDamping = _config.AirAngularDrag;
            }
        }
    }
}