using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Optional capability for components that report expected runtime failures through <see cref="SourceToMatErrorCode"/>.
    /// </summary>
    public interface ISourceToMatErrorSource
    {
        /// <summary>
        /// Raised for expected runtime failures (for example, missing files or open failures).
        /// </summary>
        public event Action<SourceToMatErrorCode, string> ErrorOccurred;
    }
}
