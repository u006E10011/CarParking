using System.Linq;
using YG;

namespace Project
{
    public static class Leaderboard
    {
        private const string ALL_TIME_OF_PASSED = "AllTimeOfPassed";
        private const string MAX_PASSED_LEVEL = "MaxPassedLevel";

        public static void SetAllTimeOfPasseg()
        {
            var passedLevel = YandexGame.savesData.PassedLevel;
            var timeOfPassege = YandexGame.savesData.TimeOfPassege;
            var allTimeOfPassege = YandexGame.savesData.AllTimeOfPassege;
            var result = 0f;

            YandexGame.savesData.TimeOfPassege.ForEach(p => result += p);

            float.TryParse(result.ToString("F2"), out result);

            if ((passedLevel.All(p => p) && timeOfPassege.All(p => p > .1f)) && result > allTimeOfPassege)
            {
                YandexGame.NewLBScoreTimeConvert(ALL_TIME_OF_PASSED, result);
                UnityEngine.Debug.Log($"<color=green>{result}</color<");
            }

            //Debug.Log($"Count: {count}\nPassedLevel: {passedLevel}\nAllTimeOfPassege: {allTimeOfPassege}\n Result: {result}");
        }

        public static void MaxPassedLevel(int level)
        {
            if(level > YandexGame.savesData.PassedLevel.FindIndex(p => p == false))
                YandexGame.NewLeaderboardScores(MAX_PASSED_LEVEL, level);
        }

    }
}