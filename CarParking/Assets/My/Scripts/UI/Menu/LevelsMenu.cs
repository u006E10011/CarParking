using UnityEngine;

namespace Project
{
    public class LevelsMenu : MonoBehaviour
    {
        [Space(10)] public AnimationMenu Animation;

        public void Open() => Animation.Open();
        public void Close() => Animation.Close();
    }
}