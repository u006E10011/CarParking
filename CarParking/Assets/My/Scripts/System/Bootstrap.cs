using UnityEngine;
using YG;

namespace Project
{
    public class Bootstrap : MonoBehaviour
    {
        private void Awake()
        {
            YandexGame.GameReadyAPI();

            LoaderConfig.Init();
        }

        private void OnEnable()
        {
            YandexGame.RewardVideoEvent += RewardAds.Ads;
        }

        private void OnDisable()
        {
            YandexGame.RewardVideoEvent -= RewardAds.Ads;
        }
    }
}