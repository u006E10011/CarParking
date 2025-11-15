using System.Collections.Generic;

namespace Project
{
    [System.Serializable]
    public class SaveData
    {
        public float AllTimeOfPassege = 0;

        public bool AllUnlockedLevel;
        public bool IsRewiedEvaluationWindow;

        public List<float> TimeOfPassege = new()
        {
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0
        };

        public List<bool> PassedLevel = new(25)
        {
            false, false, false, false, false, false, false, false, false, false,
            false, false, false, false, false, false, false, false, false, false,
            false, false, false, false, false
        };

        public List<bool> UnlockedLevel = new(25)
        {
            true, false, false, false, false, false, false, false, false, false,
            false, false, false, false, false, false, false, false, false, false,
            false, false, false, false, false
        };
    }
}