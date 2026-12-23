using OpenCVForUnity.UnityIntegration;

namespace OpenCVForUnity
{
    /// <summary>
    /// Unity integration partial of <see cref="EngineLog"/> that registers <see cref="UnityLogger"/> as the default logger.
    /// </summary>
    public static partial class EngineLog
    {
        // Static Constructor
        static partial void TrySetEngineLogger()
        {
            SetLogger(new UnityLogger());
        }
    }
}
