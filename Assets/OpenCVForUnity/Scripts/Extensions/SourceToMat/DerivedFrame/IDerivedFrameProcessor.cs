using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Processes the source layer <see cref="Mat"/> into a named derived frame with optional thinning.
    /// Extends <see cref="IDerivedFrame"/> so the same instance exposes both configuration and the published output view.
    /// </summary>
    public interface IDerivedFrameProcessor : IDerivedFrame
    {
        /// <summary>
        /// Gets the derived frame configuration.
        /// </summary>
        public DerivedFrameSettings Settings { get; }

        /// <summary>
        /// Computes the output layout signature for the given source frame.
        /// </summary>
        /// <param name="sourceFrameMat">Source layer frame mat.</param>
        /// <param name="layout">Resolved output layout when this method returns <see langword="true"/>.</param>
        /// <returns>
        /// <see langword="true"/> when a layout can be determined; otherwise <see langword="false"/>.
        /// </returns>
        public bool TryGetOutputLayout(Mat sourceFrameMat, out FrameMatLayoutSignature layout);

        /// <summary>
        /// Decides the per-tick action for this derived frame.
        /// </summary>
        /// <param name="context">Per-tick metadata from the host source.</param>
        /// <returns>The action to take this tick.</returns>
        public DerivedFrameDecision Evaluate(DerivedFrameContext context);

        /// <summary>
        /// Applies resize and color conversion from the source frame into the output buffer.
        /// Call only when <see cref="Evaluate"/> returns <see cref="DerivedFrameDecision.Recompute"/>.
        /// </summary>
        /// <param name="sourceFrameMat">Source layer frame mat.</param>
        /// <param name="outputBuffer">
        /// Reusable destination buffer sized for the derived frame output.
        /// When <see langword="null"/>, the processor uses its internal buffer.
        /// </param>
        /// <param name="context">Per-tick metadata from the host source.</param>
        /// <returns>The mat containing the processed output.</returns>
        public Mat Apply(Mat sourceFrameMat, Mat outputBuffer, DerivedFrameContext context);
    }
}
