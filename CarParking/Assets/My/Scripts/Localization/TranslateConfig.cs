using UnityEngine;

namespace Project
{
    [CreateAssetMenu(fileName = "Translate", menuName = "Config/TranslateConfig")]
    public class TranslateConfig : ScriptableObject
    {
        [TextArea] public string RU;
        [TextArea] public string EN;
        [TextArea] public string TR;
    }
}