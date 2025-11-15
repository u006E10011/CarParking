using UnityEngine;

namespace Project
{
    public static class LoaderConfig
    {
        public static LineRendererConfig LineRendererMaterialsColorConfig { get; private set; }
        public static ExplosionConfig ExplosionConfig { get; private set; }
        public static DelayLoadSceneConfig DelayLoadSceneConfig { get; private set; }
        public static CarConfig CarConfig { get; private set; }
        public static SoundConfig SoundConfig { get; private set; }
        public static TooltipConfig TooltipConfig { get; private set; }
        public static BuoyancyConfig BuoyancyConfig { get; private set; }

        public static void Init()
        {
            LineRendererMaterialsColorConfig = Resources.Load<LineRendererConfig>(Path.LINE_RENDERER_CONFIG);
            ExplosionConfig = Resources.Load<ExplosionConfig>(Path.EXPLOSION_CONFIG);
            DelayLoadSceneConfig = Resources.Load<DelayLoadSceneConfig>(Path.DELAY_LOAD_SCENE_CONFIG);
            CarConfig = Resources.Load<CarConfig>(Path.CAR_CONFIG);
            SoundConfig = Resources.Load<SoundConfig>(Path.SOUND_CONFIG);
            TooltipConfig = Resources.Load<TooltipConfig>(Path.TOOLTIP_CONFIG);
            BuoyancyConfig = Resources.Load<BuoyancyConfig>(Path.BUOYANCY_CONFIG);
        }

        public static void Log()
        {
            Debug.Log("LINE_RENDERER_CONFIG: " + LineRendererMaterialsColorConfig is null);
            Debug.Log("EXPLOSION_CONFIG: " + ExplosionConfig is null);
            Debug.Log("DELAY_LOAD_SCENE_CONFIG: " + DelayLoadSceneConfig is null);
            Debug.Log("CAR_CONFIG: " + CarConfig is null);
            Debug.Log("SOUND_CONFIG: " + SoundConfig is null);
            Debug.Log("TOOLTIP_CONFIG: " + TooltipConfig is null);
            Debug.Log("BUOYANCY_CONFIG: " + BuoyancyConfig is null);
        }
    }
}