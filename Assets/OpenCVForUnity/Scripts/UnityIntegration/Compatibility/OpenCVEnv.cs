using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
#if UNITY_2023_1_OR_NEWER
using UnityEngine;
#endif

namespace OpenCVForUnity.UnityIntegration
{
    /// <summary>
    /// OpenCV environment utilities (obsolete compatibility).
    /// </summary>
    [Obsolete("Use OpenCVForUnityEnv instead.")]
    public static class OpenCVEnv
    {
        /// <inheritdoc cref="OpenCVForUnityEnv.GetVersion"/>
        public static string GetVersion()
            => OpenCVForUnityEnv.GetVersion();

        /// <inheritdoc cref="OpenCVForUnityEnv.GetFilePath(string, bool, int)"/>
        public static string GetFilePath(string filepath, bool refresh = false, int timeout = 0)
            => OpenCVForUnityEnv.GetFilePath(filepath, refresh, timeout);

        /// <inheritdoc cref="OpenCVForUnityEnv.GetMultipleFilePaths(System.Collections.Generic.IReadOnlyList{string}, bool, int)"/>
        public static IReadOnlyList<string> GetMultipleFilePaths(IReadOnlyList<string> filepaths, bool refresh = false, int timeout = 0)
            => OpenCVForUnityEnv.GetMultipleFilePaths(filepaths, refresh, timeout);

        /// <inheritdoc cref="OpenCVForUnityEnv.GetFilePathCoroutine(string, Action{string}, Action{string, float}, Action{string, string, long}, bool, int)"/>
        public static IEnumerator GetFilePathCoroutine(
            string filepath,
            Action<string> completed,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0)
            => OpenCVForUnityEnv.GetFilePathCoroutine(filepath, completed, progressChanged, errorOccurred, refresh, timeout);

        /// <inheritdoc cref="OpenCVForUnityEnv.GetMultipleFilePathsCoroutine(System.Collections.Generic.IReadOnlyList{string}, Action{System.Collections.Generic.IReadOnlyList{string}}, Action{string}, Action{string, float}, Action{string, string, long}, bool, int)"/>
        public static IEnumerator GetMultipleFilePathsCoroutine(
            IReadOnlyList<string> filepaths,
            Action<IReadOnlyList<string>> allCompleted,
            Action<string> completed = null,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0)
            => OpenCVForUnityEnv.GetMultipleFilePathsCoroutine(filepaths, allCompleted, completed, progressChanged, errorOccurred, refresh, timeout);

#if UNITY_2023_1_OR_NEWER

        /// <inheritdoc cref="OpenCVForUnityEnv.GetFilePathAwaitableAsync(string, Action{string, float}, Action{string, string, long}, bool, int, CancellationToken)"/>
        public static async Awaitable<string> GetFilePathAsync(
            string filepath,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
            => await OpenCVForUnityEnv.GetFilePathAwaitableAsync(filepath, progressChanged, errorOccurred, refresh, timeout, cancellationToken);

        /// <inheritdoc cref="OpenCVForUnityEnv.GetMultipleFilePathsAwaitableAsync(System.Collections.Generic.IReadOnlyList{string}, Action{string}, Action{string, float}, Action{string, string, long}, bool, int, CancellationToken)"/>
        public static async Awaitable<IReadOnlyList<string>> GetMultipleFilePathsAsync(
            IReadOnlyList<string> filepaths,
            Action<string> completed = null,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
            => await OpenCVForUnityEnv.GetMultipleFilePathsAwaitableAsync(filepaths, completed, progressChanged, errorOccurred, refresh, timeout, cancellationToken);

#endif

        /// <inheritdoc cref="OpenCVForUnityEnv.GetFilePathAsync(string, Action{string, float}, Action{string, string, long}, bool, int, CancellationToken)"/>
        public static Task<string> GetFilePathTaskAsync(
            string filepath,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
            => OpenCVForUnityEnv.GetFilePathAsync(filepath, progressChanged, errorOccurred, refresh, timeout, cancellationToken);

        /// <inheritdoc cref="OpenCVForUnityEnv.GetMultipleFilePathsAsync(System.Collections.Generic.IReadOnlyList{string}, Action{string}, Action{string, float}, Action{string, string, long}, bool, int, CancellationToken)"/>
        public static Task<IReadOnlyList<string>> GetMultipleFilePathsTaskAsync(
            IReadOnlyList<string> filepaths,
            Action<string> completed = null,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
            => OpenCVForUnityEnv.GetMultipleFilePathsAsync(filepaths, completed, progressChanged, errorOccurred, refresh, timeout, cancellationToken);
    }
}
