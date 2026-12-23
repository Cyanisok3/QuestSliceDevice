using System;
using System.Collections.Generic;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Optional helpers for working with <see cref="CameraResolution"/> lists returned by camera sources.
    /// </summary>
    public static class CameraResolutionUtils
    {
        private const float FPS_TOLERANCE = 1e-4f;

        /// <summary>
        /// Returns a distinct copy sorted for stable UI display.
        /// Does not modify the input sequence. Order is width, height, then FPS ascending;
        /// FPS less than or equal to zero sorts after known FPS values for the same size.
        /// </summary>
        /// <param name="resolutions">Source list. May be <see langword="null"/> or empty.</param>
        /// <returns>A new read-only list. Never <see langword="null"/>.</returns>
        public static IReadOnlyList<CameraResolution> NormalizeDistinctSorted(
            IReadOnlyList<CameraResolution> resolutions)
        {
            if (resolutions == null || resolutions.Count == 0)
            {
                return Array.Empty<CameraResolution>();
            }

            var distinct = new List<CameraResolution>(resolutions.Count);
            for (int i = 0; i < resolutions.Count; i++)
            {
                CameraResolution candidate = resolutions[i];
                if (candidate.Width <= 0 || candidate.Height <= 0)
                {
                    continue;
                }

                if (ContainsEquivalentMode(distinct, candidate))
                {
                    continue;
                }

                distinct.Add(candidate);
            }

            if (distinct.Count <= 1)
            {
                return distinct.ToArray();
            }

            distinct.Sort(Compare);
            return distinct.ToArray();
        }

        /// <summary>
        /// Returns whether two capture modes refer to the same width, height, and FPS bucket.
        /// Unknown FPS values (less than or equal to zero) match each other for the same size.
        /// </summary>
        public static bool AreModesEquivalent(CameraResolution a, CameraResolution b)
        {
            return AreModesEquivalent(a.Width, a.Height, a.FPS, b.Width, b.Height, b.FPS);
        }

        /// <summary>
        /// Returns whether two capture modes refer to the same width, height, and FPS bucket.
        /// Unknown FPS values (less than or equal to zero) match each other for the same size.
        /// </summary>
        public static bool AreModesEquivalent(
            int width,
            int height,
            float fps,
            CameraResolution other)
        {
            return AreModesEquivalent(width, height, fps, other.Width, other.Height, other.FPS);
        }

        private static bool AreModesEquivalent(
            int widthA,
            int heightA,
            float fpsA,
            int widthB,
            int heightB,
            float fpsB)
        {
            if (widthA != widthB || heightA != heightB)
            {
                return false;
            }

            if (fpsA <= 0f && fpsB <= 0f)
            {
                return true;
            }

            if (fpsA > 0f && fpsB > 0f)
            {
                return FpsEquals(fpsA, fpsB);
            }

            return false;
        }

        private static bool ContainsEquivalentMode(List<CameraResolution> modes, CameraResolution candidate)
        {
            for (int i = 0; i < modes.Count; i++)
            {
                if (AreModesEquivalent(modes[i], candidate))
                {
                    return true;
                }
            }

            return false;
        }

        private static int Compare(CameraResolution a, CameraResolution b)
        {
            int widthCompare = a.Width.CompareTo(b.Width);
            if (widthCompare != 0)
            {
                return widthCompare;
            }

            int heightCompare = a.Height.CompareTo(b.Height);
            if (heightCompare != 0)
            {
                return heightCompare;
            }

            return CompareFps(a.FPS, b.FPS);
        }

        private static int CompareFps(float a, float b)
        {
            bool aUnknown = a <= 0f;
            bool bUnknown = b <= 0f;
            if (aUnknown && bUnknown)
            {
                return 0;
            }

            if (aUnknown)
            {
                return 1;
            }

            if (bUnknown)
            {
                return -1;
            }

            return a.CompareTo(b);
        }

        private static bool FpsEquals(float a, float b)
        {
            return Math.Abs(a - b) <= FPS_TOLERANCE;
        }
    }
}
