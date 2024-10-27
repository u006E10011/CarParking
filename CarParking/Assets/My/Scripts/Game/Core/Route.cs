using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    public class Route : MonoBehaviour
    {
        [SerializeField] private GameController _controller;
        public bool IsActive { get; private set; } = true;
        public Vector3[] LinePoints { get; private set; }

        [field: SerializeField] public LinesDrawer LinesDrawer { get; private set; }
        [field: SerializeField] public Car Car { get; private set; }
        [field: SerializeField] public Line Line {get; private set;}
        [field: SerializeField] public Parking Parking {get; private set;}

        private void OnEnable() => EventBus.Instance.OnParkingLikedToLine += OnParkingLineHandler;
        private void OnDisable() => EventBus.Instance.OnParkingLikedToLine -= OnParkingLineHandler;

        private void OnParkingLineHandler(Route route, List<Vector3> point)
        {
            if(route == this)
            {
                LinePoints = point.ToArray();
                EventBus.Instance.OnRegisterRoute(this);
            }
        }

        public void Deactivate() => IsActive = false;
    }
}