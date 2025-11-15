using System;
using UnityEngine;

namespace Project
{
    public class PlayerInput : MonoBehaviour
    {
        public static Action OnMouseDown;
        public static Action OnMouseMove;
        public static Action OnMouseUp;

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                OnMouseDown?.Invoke();
            if (Input.GetMouseButton(0))
                OnMouseMove?.Invoke();
            if (Input.GetMouseButtonUp(0))
                OnMouseUp?.Invoke();
        }
    }
}