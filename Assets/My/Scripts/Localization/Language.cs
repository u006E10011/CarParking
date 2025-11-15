namespace Project
{
    public enum LanguageType
    {
        RU,
        EN,
        TR
    }

    public static class Language
    {
        public static event System.Action OnTranslate;

        public static LanguageType Value = LanguageType.RU;

        public static void Check()
        {
            Value = YTools.LanguageDetector.Value switch
            {
                "ru" => LanguageType.RU,
                "en" => LanguageType.EN,
                "tr" => LanguageType.TR,
                _ => LanguageType.EN
            };
        }

        public static void Select(LanguageType type)
        {
            Value = type;

            OnTranslate?.Invoke();
        }
    }
}