using System;
using System.Collections.Generic;
using UnityEngine;

#if OPENCV_SENTIS_AVAILABLE
using Unity.InferenceEngine;
#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Helpers for mapping <see cref="SentisInferenceBackendKind"/> and <see cref="SentisInferenceTargetKind"/>
    /// to Sentis runtime ids and UI labels.
    /// </summary>
    /// <remarks>
    /// Sentis-specific conversion is compiled only when <c>OPENCV_SENTIS_AVAILABLE</c> is set on the main assembly.
    /// Public members are always available so Example and user assemblies can branch with
    /// <see cref="OpenCVForUnityEnv.IsSentisIntegrationAvailable"/> without defining <c>OPENCV_SENTIS_AVAILABLE</c>.
    /// </remarks>
    public static class SentisInferenceUtils
    {
        // Public Methods
        /// <summary>
        /// Returns Sentis target kinds in the same order as <c>Enum.GetValues(typeof(BackendType))</c>
        /// (numeric underlying-value order), mapped to <see cref="SentisInferenceTargetKind"/>.
        /// Unknown <c>BackendType</c> members are omitted. Returns an empty array when Sentis integration is unavailable.
        /// </summary>
        public static SentisInferenceTargetKind[] GetTargetValuesInEnumOrder()
        {
#if OPENCV_SENTIS_AVAILABLE
            if (!OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                return Array.Empty<SentisInferenceTargetKind>();
            }

            BackendType[] backendTypes = (BackendType[])Enum.GetValues(typeof(BackendType));
            List<SentisInferenceTargetKind> result = new List<SentisInferenceTargetKind>(backendTypes.Length);
            for (int i = 0; i < backendTypes.Length; i++)
            {
                if (TryFromTargetId((int)backendTypes[i], out SentisInferenceTargetKind target))
                {
                    result.Add(target);
                }
            }

            return result.ToArray();
#else
            return Array.Empty<SentisInferenceTargetKind>();
#endif
        }

        /// <summary>
        /// Converts <paramref name="backend"/> to a Sentis backend discriminator id for
        /// <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </summary>
        public static int ToBackendId(SentisInferenceBackendKind backend)
        {
            return (int)backend;
        }

        /// <summary>
        /// Converts a Sentis backend discriminator id to <see cref="SentisInferenceBackendKind"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="backendId"/> is not <see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// </exception>
        public static SentisInferenceBackendKind FromBackendId(int backendId)
        {
            if (backendId == SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS)
            {
                return SentisInferenceBackendKind.UnitySentis;
            }

            throw new ArgumentOutOfRangeException(
                nameof(backendId),
                backendId,
                "Unknown Sentis inference backend id.");
        }

        /// <summary>
        /// Returns a short display label for <paramref name="backend"/>.
        /// </summary>
        public static string GetBackendDisplayName(SentisInferenceBackendKind backend)
        {
            if (backend == SentisInferenceBackendKind.UnitySentis)
            {
                return "SENTIS";
            }

            return backend.ToString();
        }

        /// <summary>
        /// Converts <paramref name="target"/> to a Sentis runtime target id for
        /// <see cref="MultiBackendNet.SetPreferableTarget"/>.
        /// </summary>
        /// <exception cref="NotSupportedException">
        /// Thrown when <see cref="OpenCVForUnityEnv.IsSentisIntegrationAvailable"/> is <see langword="false"/>.
        /// </exception>
        public static int ToTargetId(SentisInferenceTargetKind target)
        {
            if (!OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                throw new NotSupportedException(SentisInferenceDnn.UNAVAILABLE_MESSAGE);
            }

#if OPENCV_SENTIS_AVAILABLE
            int rawTarget = (int)target;
            if (Enum.IsDefined(typeof(BackendType), rawTarget))
            {
                return rawTarget;
            }

            switch (target)
            {
                case SentisInferenceTargetKind.CPU:
                    return (int)BackendType.CPU;
                case SentisInferenceTargetKind.GPUCompute:
                    return (int)BackendType.GPUCompute;
                case SentisInferenceTargetKind.GPUPixel:
                    return (int)BackendType.GPUPixel;
                default:
                    throw new ArgumentOutOfRangeException(nameof(target), target, "Unknown Sentis inference target kind.");
            }
#else
            return (int)target;
#endif
        }

        /// <summary>
        /// Converts a Sentis runtime target id to <see cref="SentisInferenceTargetKind"/>.
        /// </summary>
        public static SentisInferenceTargetKind FromTargetId(int targetId)
        {
            if (TryFromTargetId(targetId, out SentisInferenceTargetKind target))
            {
                return target;
            }

            return (SentisInferenceTargetKind)targetId;
        }

        /// <summary>
        /// Returns a device-appropriate target, falling back from <see cref="SentisInferenceTargetKind.GPUCompute"/>
        /// to <see cref="SentisInferenceTargetKind.GPUPixel"/> when compute shaders are not supported.
        /// </summary>
        public static SentisInferenceTargetKind ResolveDefaultTargetForDevice(
            SentisInferenceTargetKind preferred = SentisInferenceTargetKind.GPUCompute)
        {
            if (!OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                return preferred;
            }

            if (!SystemInfo.supportsComputeShaders && preferred == SentisInferenceTargetKind.GPUCompute)
            {
                return SentisInferenceTargetKind.GPUPixel;
            }

            return preferred;
        }

        /// <summary>
        /// Returns a short display label for <paramref name="target"/> (Sentis <c>BackendType</c> name when integrated).
        /// </summary>
        public static string GetTargetDisplayName(SentisInferenceTargetKind target)
        {
#if OPENCV_SENTIS_AVAILABLE
            if (OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                int targetId = ToTargetId(target);
                if (Enum.IsDefined(typeof(BackendType), targetId))
                {
                    return ((BackendType)targetId).ToString();
                }
            }
#endif

            return target.ToString();
        }

        private static bool TryFromTargetId(int targetId, out SentisInferenceTargetKind target)
        {
#if OPENCV_SENTIS_AVAILABLE
            if (OpenCVForUnityEnv.IsSentisIntegrationAvailable && Enum.IsDefined(typeof(BackendType), targetId))
            {
                switch ((BackendType)targetId)
                {
                    case BackendType.CPU:
                        target = SentisInferenceTargetKind.CPU;
                        return true;
                    case BackendType.GPUCompute:
                        target = SentisInferenceTargetKind.GPUCompute;
                        return true;
                    case BackendType.GPUPixel:
                        target = SentisInferenceTargetKind.GPUPixel;
                        return true;
                }
            }
#endif

            target = default;
            return false;
        }
    }
}
