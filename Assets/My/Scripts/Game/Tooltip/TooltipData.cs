using UnityEngine;

namespace Project
{
    [System.Serializable]
    public class TooltipData
    {
        [field: SerializeField] public int Index {get; private set;}
        [field: SerializeField] public TranslateConfig Tooltip { get; private set; }
    }
}