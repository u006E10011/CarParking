using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "LineRendererConfig", menuName = "Config/LineRendererConfig")]
    public class LineRendererConfig : ScriptableObject
    {
        [field: SerializeField] public List<Color32> Color { get; private set; } = new(7);
        [field: SerializeField] public float MinDistancePoint { get; private set; } = 0.05f;
        [field: SerializeField] public float MaxDistancePoint { get; private set; } = 0.05f;
    }
}