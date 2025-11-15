using UnityEngine;

namespace Project
{
    public struct ContactInfo
    {
        public bool Contacted;
        public Vector3 Point;
        public Collider Collider;
        public Transform Transform;
    }

    public class RaycastDetection
    {
        public const int LAYER = 10;

#pragma warning disable IDE0052
        private readonly Camera _camera;
#pragma warning restore IDE0052 

        public RaycastDetection(Camera camera)
        {
            _camera = camera;
            _camera = Camera.main;
        }

        public ContactInfo RayCast()
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
            bool hit = Physics.Raycast(ray, out RaycastHit info, float.PositiveInfinity, 1 << LAYER);

            return new ContactInfo
            {
                Contacted = hit,
                Point = info.point,
                Collider = info.collider,
                Transform = info.transform
            };
        }
    }
}