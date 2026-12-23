#if !UNITY_WSA_10_0

using System;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Helpers for mapping <see cref="OpenCVDnnInferenceBackendKind"/>,
    /// <see cref="OpenCVDnnInferenceTargetKind"/>, and <see cref="OpenCVDnnInferenceEngineKind"/>
    /// to OpenCV DNN runtime ids and UI labels.
    /// </summary>
    public static class OpenCVDnnInferenceUtils
    {
        // Public Methods
        /// <summary>
        /// Converts <paramref name="backend"/> to an OpenCV <c>DNN_BACKEND_*</c> id for
        /// <see cref="OpenCVDnnInferenceNet.SetPreferableBackend"/>.
        /// </summary>
        public static int ToBackendId(OpenCVDnnInferenceBackendKind backend)
        {
            return (int)backend;
        }

        /// <summary>
        /// Converts an OpenCV <c>DNN_BACKEND_*</c> id to <see cref="OpenCVDnnInferenceBackendKind"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="backendId"/> is not a known OpenCV DNN backend constant.
        /// </exception>
        public static OpenCVDnnInferenceBackendKind FromBackendId(int backendId)
        {
            if (OpenCVDnnInferenceNet.IsKnownBackendId(backendId)
                && Enum.IsDefined(typeof(OpenCVDnnInferenceBackendKind), backendId))
            {
                return (OpenCVDnnInferenceBackendKind)backendId;
            }

            throw new ArgumentOutOfRangeException(
                nameof(backendId),
                backendId,
                "Unknown OpenCV DNN backend id.");
        }

        /// <summary>
        /// Returns a short display label for <paramref name="backend"/>.
        /// </summary>
        public static string GetBackendDisplayName(OpenCVDnnInferenceBackendKind backend)
        {
            return OpenCVDnnInferenceNet.GetBackendDisplayString(ToBackendId(backend));
        }

        /// <summary>
        /// Converts <paramref name="target"/> to an OpenCV <c>DNN_TARGET_*</c> id for
        /// <see cref="OpenCVDnnInferenceNet.SetPreferableTarget"/>.
        /// </summary>
        public static int ToTargetId(OpenCVDnnInferenceTargetKind target)
        {
            return (int)target;
        }

        /// <summary>
        /// Converts an OpenCV <c>DNN_TARGET_*</c> id to <see cref="OpenCVDnnInferenceTargetKind"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="targetId"/> is not a known OpenCV DNN target constant.
        /// </exception>
        public static OpenCVDnnInferenceTargetKind FromTargetId(int targetId)
        {
            if (OpenCVDnnInferenceNet.IsKnownTargetId(targetId)
                && Enum.IsDefined(typeof(OpenCVDnnInferenceTargetKind), targetId))
            {
                return (OpenCVDnnInferenceTargetKind)targetId;
            }

            throw new ArgumentOutOfRangeException(
                nameof(targetId),
                targetId,
                "Unknown OpenCV DNN target id.");
        }

        /// <summary>
        /// Returns a short display label for <paramref name="target"/>.
        /// </summary>
        public static string GetTargetDisplayName(OpenCVDnnInferenceTargetKind target)
        {
            return OpenCVDnnInferenceNet.GetTargetDisplayString(ToTargetId(target));
        }

        /// <summary>
        /// Converts <paramref name="engine"/> to an OpenCV <c>ENGINE_*</c> id for
        /// <see cref="OpenCVDnnInferenceDnn.ReadNet(string, int)"/>.
        /// </summary>
        public static int ToEngineId(OpenCVDnnInferenceEngineKind engine)
        {
            return (int)engine;
        }

        /// <summary>
        /// Converts an OpenCV <c>ENGINE_*</c> id to <see cref="OpenCVDnnInferenceEngineKind"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="engineId"/> is not a known OpenCV DNN engine constant.
        /// </exception>
        public static OpenCVDnnInferenceEngineKind FromEngineId(int engineId)
        {
            if (OpenCVDnnInferenceDnn.IsKnownEngineId(engineId)
                && Enum.IsDefined(typeof(OpenCVDnnInferenceEngineKind), engineId))
            {
                return (OpenCVDnnInferenceEngineKind)engineId;
            }

            throw new ArgumentOutOfRangeException(
                nameof(engineId),
                engineId,
                "Unknown OpenCV DNN engine id.");
        }

        /// <summary>
        /// Returns a short display label for <paramref name="engine"/>.
        /// </summary>
        public static string GetEngineDisplayName(OpenCVDnnInferenceEngineKind engine)
        {
            return OpenCVDnnInferenceDnn.GetEngineDisplayString(ToEngineId(engine));
        }
    }
}

#endif
