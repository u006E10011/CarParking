namespace Project
{
    public static class RewardAds
    {
        public const int SKIP_LEVEL = 0;

        public static void Ads(int index)
        {
            switch (index)
            {
                case 0:
                    EventBus.Instance.OnSkipLevel?.Invoke();
                    break;
            }
        }
    }
}
