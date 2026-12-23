using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Resolves Unity-side file paths for SourceToMat helpers.
    /// Accepts a path relative to the <c>StreamingAssets</c> folder or an absolute URI/path string,
    /// and returns a host-resolved readable path for Extensions grabbers and options.
    /// </summary>
    /// <remarks>
    /// Use <see cref="ResolvePath"/> / <see cref="ResolvePathAsync"/> for OpenCV file I/O consumers
    /// (for example <c>VideoCapture</c> and image codecs).
    /// Use <see cref="ResolveVideoPlayerPath"/> / <see cref="ResolveVideoPlayerPathAsync"/> for
    /// Unity <c>VideoPlayer</c> URL loading (for example on WebGL, where a StreamingAssets HTTP URL is required).
    /// </remarks>
    public static class SourceToMatUnityPath
    {
        // Public Methods
        /// <summary>
        /// Synchronously resolves <paramref name="requestedPath"/> to a readable file path.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <param name="refresh">
        /// [Android] When <see langword="false"/>, an existing copied file is reused. When <see langword="true"/>, the file is always copied.
        /// </param>
        /// <param name="timeout">
        /// [Android] UnityWebRequest timeout in seconds. <c>0</c> means no timeout.
        /// </param>
        /// <returns>
        /// The resolved readable path, or <see cref="string.Empty"/> when resolution fails.
        /// Helpers should report <see cref="SourceToMatErrorCode.FILE_PATH_NOT_RESOLVED"/> for empty results.
        /// </returns>
        public static string ResolvePath(string requestedPath, bool refresh = false, int timeout = 0)
        {
            if (string.IsNullOrEmpty(requestedPath))
            {
                return string.Empty;
            }

            if (TryGetAbsolutePath(requestedPath, out string absolutePath))
            {
                return absolutePath;
            }

            return OpenCVForUnityEnv.GetFilePath(requestedPath, refresh, timeout);
        }

        /// <summary>
        /// Attempts to resolve <paramref name="requestedPath"/> to a readable file path.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <param name="resolvedPath">
        /// When this method returns <see langword="true"/>, receives the resolved readable path.
        /// Otherwise <see cref="string.Empty"/>.
        /// </param>
        /// <param name="refresh">
        /// [Android] When <see langword="false"/>, an existing copied file is reused. When <see langword="true"/>, the file is always copied.
        /// </param>
        /// <param name="timeout">
        /// [Android] UnityWebRequest timeout in seconds. <c>0</c> means no timeout.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when a non-empty resolved path is available; otherwise <see langword="false"/>.
        /// </returns>
        public static bool TryResolvePath(string requestedPath, out string resolvedPath, bool refresh = false, int timeout = 0)
        {
            resolvedPath = ResolvePath(requestedPath, refresh, timeout);
            return !string.IsNullOrEmpty(resolvedPath);
        }

        /// <summary>
        /// Asynchronously resolves <paramref name="requestedPath"/> to a readable file path.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <param name="progressChanged">
        /// Optional callback invoked while a platform copy/download is in progress.
        /// </param>
        /// <param name="errorOccurred">
        /// Optional callback invoked when a platform copy/download fails.
        /// </param>
        /// <param name="refresh">
        /// [Android] When <see langword="false"/>, an existing copied file is reused. When <see langword="true"/>, the file is always copied.
        /// </param>
        /// <param name="timeout">
        /// [Android] UnityWebRequest timeout in seconds. <c>0</c> means no timeout.
        /// </param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A task that completes with the resolved readable path, or <see cref="string.Empty"/> when resolution fails.
        /// </returns>
        public static Task<string> ResolvePathAsync(
            string requestedPath,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(requestedPath))
            {
                return Task.FromResult(string.Empty);
            }

            if (TryGetAbsolutePath(requestedPath, out string absolutePath))
            {
                return Task.FromResult(absolutePath);
            }

            return OpenCVForUnityEnv.GetFilePathAsync(
                requestedPath,
                progressChanged,
                errorOccurred,
                refresh,
                timeout,
                cancellationToken);
        }

        /// <summary>
        /// Synchronously resolves <paramref name="requestedPath"/> to a URL or path suitable for Unity <c>VideoPlayer</c>.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <returns>
        /// A <c>VideoPlayer</c>-loadable URL or path, or <see cref="string.Empty"/> when <paramref name="requestedPath"/> is empty.
        /// Relative paths are combined with <see cref="Application.streamingAssetsPath"/> without copying via <see cref="OpenCVForUnityEnv"/>.
        /// </returns>
        /// <remarks>
        /// <para>
        /// This resolver targets Unity <see cref="VideoPlayer"/> (<c>VideoPlayer.url</c>), not OpenCV file I/O.
        /// Use <see cref="ResolvePath"/> for <c>VideoCapture</c> and image codecs.
        /// </para>
        /// <para>
        /// Absolute URIs (<c>http://</c>, <c>https://</c>, <c>file://</c>, and other schemes accepted by
        /// <see cref="System.Uri"/>) are returned unchanged. Relative paths are prefixed with
        /// <see cref="Application.streamingAssetsPath"/>.
        /// </para>
        /// <para>
        /// On WebGL, <see cref="Application.streamingAssetsPath"/> is typically an HTTP(S) URL rather than a local
        /// directory path. The returned value is suitable for <c>VideoPlayer.url</c> in that environment.
        /// Do not substitute <see cref="ResolvePath"/> here; OpenCV copy/download resolution is not used.
        /// </para>
        /// </remarks>
        public static string ResolveVideoPlayerPath(string requestedPath)
        {
            if (string.IsNullOrEmpty(requestedPath))
            {
                return string.Empty;
            }

            if (TryGetAbsolutePath(requestedPath, out string absolutePath))
            {
                return absolutePath;
            }

            return Path.Combine(Application.streamingAssetsPath, requestedPath);
        }

        /// <summary>
        /// Attempts to resolve <paramref name="requestedPath"/> to a URL or path suitable for Unity <c>VideoPlayer</c>.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <param name="resolvedPath">
        /// When this method returns <see langword="true"/>, receives the resolved <c>VideoPlayer</c> URL or path.
        /// Otherwise <see cref="string.Empty"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when a non-empty resolved path is available; otherwise <see langword="false"/>.
        /// </returns>
        public static bool TryResolveVideoPlayerPath(string requestedPath, out string resolvedPath)
        {
            resolvedPath = ResolveVideoPlayerPath(requestedPath);
            return !string.IsNullOrEmpty(resolvedPath);
        }

        /// <summary>
        /// Asynchronously resolves <paramref name="requestedPath"/> to a URL or path suitable for Unity <c>VideoPlayer</c>.
        /// </summary>
        /// <param name="requestedPath">
        /// A path relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
        /// </param>
        /// <param name="progressChanged">
        /// Unused. Kept for API parity with <see cref="ResolvePathAsync"/>.
        /// </param>
        /// <param name="errorOccurred">
        /// Unused. Kept for API parity with <see cref="ResolvePathAsync"/>.
        /// </param>
        /// <param name="refresh">
        /// Unused. Kept for API parity with <see cref="ResolvePathAsync"/>.
        /// </param>
        /// <param name="timeout">
        /// Unused. Kept for API parity with <see cref="ResolvePathAsync"/>.
        /// </param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A task that completes with a <c>VideoPlayer</c>-loadable URL or path, or <see cref="string.Empty"/> when resolution fails.
        /// </returns>
        /// <remarks>
        /// Performs the same resolution as <see cref="ResolveVideoPlayerPath"/>; platform copy/download callbacks are unused.
        /// </remarks>
        public static Task<string> ResolveVideoPlayerPathAsync(
            string requestedPath,
            Action<string, float> progressChanged = null,
            Action<string, string, long> errorOccurred = null,
            bool refresh = false,
            int timeout = 0,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(ResolveVideoPlayerPath(requestedPath));
        }

        // Private Methods
        private static bool TryGetAbsolutePath(string requestedPath, out string absolutePath)
        {
            if (Uri.TryCreate(requestedPath, UriKind.Absolute, out Uri absoluteUri))
            {
                absolutePath = absoluteUri.OriginalString;
                return true;
            }

            absolutePath = string.Empty;
            return false;
        }
    }
}
