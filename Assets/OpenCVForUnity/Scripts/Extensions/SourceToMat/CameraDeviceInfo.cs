using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Describes a camera device entry for device enumeration.
    /// </summary>
    public readonly struct CameraDeviceInfo : IEquatable<CameraDeviceInfo>
    {
        /// <summary>
        /// Gets the device index.
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// Gets the device name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Initializes a new <see cref="CameraDeviceInfo"/> instance.
        /// </summary>
        /// <param name="index">Device index.</param>
        /// <param name="name">Device name.</param>
        public CameraDeviceInfo(int index, string name)
        {
            Index = index;
            Name = name;
        }

        /// <summary>
        /// Returns a value indicating whether this instance equals another <see cref="CameraDeviceInfo"/>.
        /// </summary>
        /// <param name="other">The other instance.</param>
        /// <returns><see langword="true"/> when both index and name match; otherwise <see langword="false"/>.</returns>
        public bool Equals(CameraDeviceInfo other)
        {
            return Index == other.Index && Name == other.Name;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is CameraDeviceInfo other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            unchecked
            {
                return (Index * 397) ^ (Name != null ? Name.GetHashCode() : 0);
            }
        }

        /// <summary>
        /// Returns a string representation of this device entry.
        /// </summary>
        /// <returns>A string describing index and name.</returns>
        public override string ToString()
        {
            return $"CameraDeviceInfo(Index:{Index}, Name:{Name})";
        }

        /// <summary>
        /// Compares two <see cref="CameraDeviceInfo"/> values for equality.
        /// </summary>
        public static bool operator ==(CameraDeviceInfo left, CameraDeviceInfo right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two <see cref="CameraDeviceInfo"/> values for inequality.
        /// </summary>
        public static bool operator !=(CameraDeviceInfo left, CameraDeviceInfo right)
        {
            return !left.Equals(right);
        }
    }
}
