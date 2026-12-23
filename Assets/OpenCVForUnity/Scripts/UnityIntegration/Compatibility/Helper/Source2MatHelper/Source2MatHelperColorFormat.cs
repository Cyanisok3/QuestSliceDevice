using System;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Pixel channel layouts supported as input or output by <see cref="ISource2MatHelper"/> implementations.
    /// </summary>
    [Obsolete("Use SourceToMatColorFormat instead.", false)]
    public enum Source2MatHelperColorFormat : int
    {
        GRAY = 0,
        RGB,
        BGR,
        RGBA,
        BGRA,
    }
}
