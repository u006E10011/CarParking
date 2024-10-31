using UnityEngine;
using YG;

namespace Project
{
    public class Bootstrap : MonoBehaviour
    {
        private void Awake()
        {
            LoaderConfig.Init();
            Language.Check();
        }

        private void OnEnable()
        {
            YandexGame.RewardVideoEvent += RewardAds.Ads;
        }

        private void OnDisable()
        {
            YandexGame.RewardVideoEvent -= RewardAds.Ads;
        }

        private void Start()
        {
            YandexGame.GameReadyAPI();
        }
    }
}