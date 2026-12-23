using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Describes a supported camera resolution mode.
    /// </summary>
    public readonly struct CameraResolution : IEquatable<CameraResolution>
    {
        /// <summary>
        /// Gets the frame width in pixels.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Gets the frame height in pixels.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Gets the mode frame rate in Hz. Values less than or equal to zero mean unspecified or unknown.
        /// </summary>
        public float FPS { get; }

        /// <summary>
        /// Initializes a new <see cref="CameraResolution"/> instance.
        /// </summary>
        /// <param name="width">Frame width in pixels.</param>
        /// <param name="height">Frame height in pixels.</param>
        /// <param name="fps">Mode frame rate in Hz. Use zero or negative for unspecified.</param>
        public CameraResolution(int width, int height, float fps)
        {
            Width = width;
            Height = height;
            FPS = fps;
        }

        /// <summary>
        /// Returns a value indicating whether this instance equals another <see cref="CameraResolution"/>.
        /// </summary>
        /// <param name="other">The other instance.</param>
        /// <returns><see langword="true"/> when width, height, and FPS match; otherwise <see langword="false"/>.</returns>
        public bool Equals(CameraResolution other)
        {
            return Width == other.Width && Height == other.Height && FPS.Equals(other.FPS);
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is CameraResolution other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Width;
                hash = (hash * 397) ^ Height;
                hash = (hash * 397) ^ FPS.GetHashCode();
                return hash;
            }
        }

        /// <summary>
        /// Returns a string representation of this resolution mode.
        /// </summary>
        /// <returns>A string describing width, height, and FPS.</returns>
        public override string ToString()
        {
            return $"CameraResolution(Width:{Width}, Height:{Height}, FPS:{FPS})";
        }

        /// <summary>
        /// Compares two <see cref="CameraResolution"/> values for equality.
        /// </summary>
        public static bool operator ==(CameraResolution left, CameraResolution right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two <see cref="CameraResolution"/> values for inequality.
        /// </summary>
        public static bool operator !=(CameraResolution left, CameraResolution right)
        {
            return !left.Equals(right);
        }
    }
}
