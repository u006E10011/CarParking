using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    public class Line : MonoBehaviour
    {
        [SerializeField] private LineRenderer _lineRenderer;

        public List<Vector3> Point { get; private set; } = new();

        private float _pointFixedYAxis;
        private Material _material;

        private void Start()
        {
            _pointFixedYAxis = _lineRenderer.GetPosition(0).y;
            Clear();
        }

        public void Activate()
        {
            gameObject.SetActive(true);
        }

        public void SetColor(Color color) => _lineRenderer.sharedMaterial.color = color;
        public void SetMaterial(Material material)
        {
            _material = material;
            _lineRenderer.sharedMaterial = material;
        }

        public void SetPosition(int index, Vector3 position) => _lineRenderer.SetPosition(index, position);

        public void Clear()
        {
            _lineRenderer.positionCount = 0;
            Point.Clear();
            gameObject.SetActive(false);
        }

        public void AddPoint(Vector3 newPoint)
        {
            newPoint.y = _pointFixedYAxis;

            var distance = Vector3.Distance(newPoint, GetLastPoint());
            var condition = distance > LoaderConfig.LineRendererMaterialsColorConfig.MinDistancePoint && distance < LoaderConfig.LineRendererMaterialsColorConfig.MaxDistancePoint;

            if (Point.Count >= 1 && !condition)
                return;

            _material.mainTextureScale = new Vector2(Point.Count, 1);
            Point.Add(newPoint);
            UpdateLine(newPoint);
        }

        private Vector3 GetLastPoint()
        {
            if (Point.Count == 0)
                return Vector3.zero;

            return _lineRenderer.GetPosition(Point.Count - 1);
        }

        private void UpdateLine(Vector3 newPoint)
        {
            _lineRenderer.positionCount = Point.Count;
            _lineRenderer.SetPosition(Point.Count - 1, newPoint);
        }
    }
}