using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "CarConfig", menuName = "Config/CarConfig")]
    public class CarConfig : ScriptableObject
    {
        [field: SerializeField] public List<GameObject> Cars = new();
    }
}