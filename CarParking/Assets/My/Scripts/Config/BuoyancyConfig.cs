using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "BuoyancyConfig", menuName = "Config/BuoyancyConfig")]
    public class BuoyancyConfig : ScriptableObject
    {
        [field: SerializeField] public float UnderWaterDrag { get; private set; }
        [field: SerializeField] public float UnderWaterAngularDrag { get; private set; }
        [field: SerializeField] public float AirDrag { get; private set; }
        [field: SerializeField] public float AirAngularDrag{ get; private set; }
        [field: SerializeField] public float FloatingPower { get; private set; }
        [field: SerializeField] public float WaterHeight { get; private set; }
    }
}