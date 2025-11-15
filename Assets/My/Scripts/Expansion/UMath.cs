namespace Project
{
    public static class UMath
    {
        public static float Percent(object currentValue, object maxValue)
        {
            float percent = (float)maxValue / 100;
            return (float)currentValue / percent;
        }

    }
}