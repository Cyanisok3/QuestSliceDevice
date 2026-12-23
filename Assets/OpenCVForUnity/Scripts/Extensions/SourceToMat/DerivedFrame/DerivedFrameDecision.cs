namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Per-tick action for a derived frame.
    /// </summary>
    public enum DerivedFrameDecision
    {
        /// <summary>
        /// Do not publish an update this tick; keep the previous output buffer.
        /// </summary>
        Skip = 0,

        /// <summary>
        /// Recompute the derived frame output from the current source <see cref="OpenCVForUnity.CoreModule.Mat"/>.
        /// </summary>
        Recompute,
    }
}
