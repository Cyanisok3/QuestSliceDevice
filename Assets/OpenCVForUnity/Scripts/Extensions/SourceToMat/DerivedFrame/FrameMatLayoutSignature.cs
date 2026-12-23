using System;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Immutable layout identity for a <see cref="OpenCVForUnity.CoreModule.Mat"/> frame buffer (columns, rows, OpenCV type).
    /// </summary>
    public readonly struct FrameMatLayoutSignature : IEquatable<FrameMatLayoutSignature>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FrameMatLayoutSignature"/> struct.
        /// </summary>
        /// <param name="cols">Column count.</param>
        /// <param name="rows">Row count.</param>
        /// <param name="matType">OpenCV matrix type.</param>
        public FrameMatLayoutSignature(int cols, int rows, int matType)
        {
            Cols = cols;
            Rows = rows;
            MatType = matType;
        }

        /// <summary>
        /// Gets the column count.
        /// </summary>
        public int Cols { get; }

        /// <summary>
        /// Gets the row count.
        /// </summary>
        public int Rows { get; }

        /// <summary>
        /// Gets the OpenCV matrix type.
        /// </summary>
        public int MatType { get; }

        /// <inheritdoc/>
        public bool Equals(FrameMatLayoutSignature other) =>
            Cols == other.Cols && Rows == other.Rows && MatType == other.MatType;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is FrameMatLayoutSignature other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(Cols, Rows, MatType);
    }
}
