using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "ExplosionConfig", menuName = "Config/ExplosionConfig")]
    public class ExplosionConfig : ScriptableObject
    {
        [field: SerializeField] public float Force { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public float UpForceToss { get; private set; } = 2;
        [field: SerializeField] public float Angle { get; private set; } = 10;
    }
}