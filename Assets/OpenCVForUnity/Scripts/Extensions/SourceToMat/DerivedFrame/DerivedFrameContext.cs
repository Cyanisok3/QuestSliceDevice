namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Read-only per-tick metadata passed to derived frame processors.
    /// Input <see cref="OpenCVForUnity.CoreModule.Mat"/> data is supplied separately to <see cref="IDerivedFrameProcessor.Apply"/>.
    /// </summary>
    public readonly struct DerivedFrameContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DerivedFrameContext"/> struct.
        /// </summary>
        /// <param name="sourceDidUpdateThisFrame">
        /// <see langword="true"/> when the source layer produced a new frame this tick.
        /// </param>
        /// <param name="sourceUpdateIndex">Cumulative successful grab count since initialization.</param>
        /// <param name="tickIndex">Cumulative tick count while playing.</param>
        /// <param name="deltaTime">Elapsed time in seconds since the previous tick.</param>
        /// <param name="sourceOutputColorFormat">Source layer output color format.</param>
        public DerivedFrameContext(
            bool sourceDidUpdateThisFrame,
            int sourceUpdateIndex,
            int tickIndex,
            float deltaTime,
            SourceToMatColorFormat sourceOutputColorFormat)
        {
            SourceDidUpdateThisFrame = sourceDidUpdateThisFrame;
            SourceUpdateIndex = sourceUpdateIndex;
            TickIndex = tickIndex;
            DeltaTime = deltaTime;
            SourceOutputColorFormat = sourceOutputColorFormat;
        }

        /// <summary>
        /// Gets whether the source layer produced a new frame this tick.
        /// </summary>
        public bool SourceDidUpdateThisFrame { get; }

        /// <summary>
        /// Gets the cumulative successful grab count since initialization.
        /// </summary>
        public int SourceUpdateIndex { get; }

        /// <summary>
        /// Gets the cumulative tick count while playing.
        /// </summary>
        public int TickIndex { get; }

        /// <summary>
        /// Gets the elapsed time in seconds since the previous tick.
        /// </summary>
        public float DeltaTime { get; }

        /// <summary>
        /// Gets the source layer output color format.
        /// </summary>
        public SourceToMatColorFormat SourceOutputColorFormat { get; }
    }
}
