using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "DelayLoadSceneConfig", menuName = "Config/DelayLoadSceneConfig")]
    public class DelayLoadSceneConfig : ScriptableObject
    {
        [field: SerializeField] public float DelayToWin { get; private set; }
        [field: SerializeField] public float DelayToGameOver { get; private set; }
        [field: SerializeField] public float DelayMoveToScene { get; private set; }
    }
}