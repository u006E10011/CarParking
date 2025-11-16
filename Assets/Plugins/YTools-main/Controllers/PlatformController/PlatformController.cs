using UnityEngine;

namespace YTools
{
    public class PlatformController : PersistentSingleton<PlatformController>
    {
        [SerializeField] private PlatformType _type = PlatformType.PC;

        public PlatformType Type
        {
            get
            {
#if UNITY_EDITOR
                return _type;
#elif UNITY_WEBGL
            return _type = Playgama.Bridge.device.type == Playgama.Modules.Device.DeviceType.Mobile ? PlatformType.Mobile : PlatformType.PC;
#elif UNITY_ANDROID
            return _type = PlatformType.Mobile;
#else
            return _type;
#endif
            }
        }

        public void Set(PlatformType type) => _type = type;
    }
}