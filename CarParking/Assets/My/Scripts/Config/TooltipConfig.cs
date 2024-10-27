using System.Collections.Generic;
using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "TooltipConfig", menuName = "Config/TooltipConfig")]
    public class TooltipConfig : ScriptableObject
    {
        [field: SerializeField] public float DelayClose { get; private set; }
        [field: SerializeField] public List<TooltipData> Data { get; private set; }
    }
}