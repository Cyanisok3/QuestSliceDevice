using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Describes a Unity WebCam device entry for device enumeration.
    /// </summary>
    /// <remarks>
    /// Distinct from <see cref="OpenCVForUnity.Extensions.SourceToMat.CameraDeviceInfo"/>,
    /// which carries only index and name for engine-agnostic listing.
    /// </remarks>
    public readonly struct UnityCameraDeviceInfo : IEquatable<UnityCameraDeviceInfo>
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
        /// Gets a value indicating whether the device is front-facing.
        /// </summary>
        public bool IsFrontFacing { get; }

        /// <summary>
        /// Gets the Unity WebCam device kind.
        /// </summary>
        public WebCamKind Kind { get; }

        /// <summary>
        /// Initializes a new <see cref="UnityCameraDeviceInfo"/> instance.
        /// </summary>
        /// <param name="index">Device index.</param>
        /// <param name="name">Device name.</param>
        /// <param name="isFrontFacing">Whether the device is front-facing.</param>
        /// <param name="kind">Unity WebCam device kind.</param>
        public UnityCameraDeviceInfo(int index, string name, bool isFrontFacing, WebCamKind kind)
        {
            Index = index;
            Name = name;
            IsFrontFacing = isFrontFacing;
            Kind = kind;
        }

        /// <summary>
        /// Returns a value indicating whether this instance equals another <see cref="UnityCameraDeviceInfo"/>.
        /// </summary>
        /// <param name="other">The other instance.</param>
        /// <returns><see langword="true"/> when all fields match; otherwise <see langword="false"/>.</returns>
        public bool Equals(UnityCameraDeviceInfo other)
        {
            return Index == other.Index
                && Name == other.Name
                && IsFrontFacing == other.IsFrontFacing
                && Kind == other.Kind;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is UnityCameraDeviceInfo other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Index * 397;
                hash = (hash * 397) ^ (Name != null ? Name.GetHashCode() : 0);
                hash = (hash * 397) ^ IsFrontFacing.GetHashCode();
                hash = (hash * 397) ^ Kind.GetHashCode();
                return hash;
            }
        }

        /// <summary>
        /// Returns a string representation of this device entry.
        /// </summary>
        /// <returns>A string describing index, name, facing, and kind.</returns>
        public override string ToString()
        {
            return $"UnityCameraDeviceInfo(Index:{Index}, Name:{Name}, IsFrontFacing:{IsFrontFacing}, Kind:{Kind})";
        }

        /// <summary>
        /// Compares two <see cref="UnityCameraDeviceInfo"/> values for equality.
        /// </summary>
        public static bool operator ==(UnityCameraDeviceInfo left, UnityCameraDeviceInfo right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two <see cref="UnityCameraDeviceInfo"/> values for inequality.
        /// </summary>
        public static bool operator !=(UnityCameraDeviceInfo left, UnityCameraDeviceInfo right)
        {
            return !left.Equals(right);
        }
    }
}
