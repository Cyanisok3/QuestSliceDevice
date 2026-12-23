using System;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// OpenCV Debug utilities.
    /// </summary>
    public static class OpenCVDebug
    {
#pragma warning disable 0414
        // Private Fields
        /// <summary>
        /// If true, the error log of the Native side OpenCV will be displayed via <see cref="EngineLog"/>.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _openCVDebugMode = false;

        /// <summary>
        /// If true, <see cref="CvException"/> is thrown instead of calling <see cref="EngineLog.LogError(object)"/>.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _throwOpenCVException = false;

        /// <summary>
        /// Callback called when an OpenCV error occurs on the Native side.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static Action<string> _openCVSetDebugModeCallback;
#pragma warning restore 0414

        // Public Methods
        /// <summary>
        /// Gets whether debug mode is enabled.
        /// </summary>
        /// <returns>True if debug mode is enabled, false otherwise.</returns>
        public static bool IsDebugMode()
        {
            return _openCVDebugMode;
        }

        /// <summary>
        /// Gets whether OpenCV exceptions are thrown.
        /// </summary>
        /// <returns>True if exceptions are thrown, false otherwise.</returns>
        public static bool IsThrowException()
        {
            return _throwOpenCVException;
        }

        /// <summary>
        /// Sets the debug mode.
        /// </summary>
        /// <remarks>
        /// If debugMode is true, the error log of the Native side OpenCV will be displayed via <see cref="EngineLog"/>. However, if throwException is true, <see cref="CvException"/> is thrown instead of calling <see cref="EngineLog.LogError(object)"/>.
        /// </remarks>
        /// <example>
        /// Please use as follows.
        /// <code>
        /// {
        ///     // CvException handling
        ///     // Publish CvException to EngineLog.LogError.
        ///     OpenCVDebug.SetDebugMode(true, false);
        ///
        ///     Mat m3 = m1 / m2; // element type is different.
        ///
        ///     OpenCVDebug.SetDebugMode(false);
        ///
        ///
        ///     // Throw CvException.
        ///     OpenCVDebug.SetDebugMode(true, true);
        ///
        ///     try
        ///     {
        ///         Mat m4 = m1 / m2; // element type is different.
        ///     }
        ///     catch (Exception e)
        ///     {
        ///         EngineLog.Log("CvException: " + e);
        ///     }
        ///
        ///     OpenCVDebug.SetDebugMode(false);
        /// }
        /// </code>
        /// </example>
        /// <param name="debugMode">
        /// If true, the error log of the Native side OpenCV will be displayed via <see cref="EngineLog"/>.
        /// </param>
        /// <param name="throwException">
        /// If true, <see cref="CvException"/> is thrown instead of calling <see cref="EngineLog.LogError(object)"/>.
        /// </param>
        public static void SetDebugMode(bool debugMode, bool throwException = false)
        {
            SetDebugModeInternal(debugMode, throwException, _openCVSetDebugModeCallback);
        }

        /// <summary>
        /// Sets the debug mode with a callback.
        /// </summary>
        /// <remarks>
        /// If debugMode is true, the error log of the Native side OpenCV will be displayed via <see cref="EngineLog"/>. However, if throwException is true, <see cref="CvException"/> is thrown instead of calling <see cref="EngineLog.LogError(object)"/>.
        /// The callback is maintained even when debug mode is turned off, allowing it to be reused when debug mode is turned on again.
        /// To clear the callback, call this method with null as the callback parameter.
        /// </remarks>
        /// <example>
        /// Please use as follows.
        /// <code>
        /// {
        ///     // CvException handling
        ///     // Publish CvException to EngineLog.LogError.
        ///     OpenCVDebug.SetDebugMode(true, false);
        ///
        ///     Mat m3 = m1 / m2; // element type is different.
        ///
        ///     OpenCVDebug.SetDebugMode(false);
        ///
        ///
        ///     // Throw CvException.
        ///     OpenCVDebug.SetDebugMode(true, true);
        ///
        ///     try
        ///     {
        ///         Mat m4 = m1 / m2; // element type is different.
        ///     }
        ///     catch (Exception e)
        ///     {
        ///         EngineLog.Log("CvException: " + e);
        ///     }
        ///
        ///     // Callback string of CvException.
        ///     OpenCVDebug.SetDebugMode(true, true, (str) =>
        ///     {
        ///         EngineLog.Log("CvException: " + str);
        ///     });
        ///
        ///     try
        ///     {
        ///         Mat m4 = m1 / m2; // element type is different.
        ///     }
        ///     catch (Exception e)
        ///     {
        ///         EngineLog.Log("CvException: " + e);
        ///     }
        ///
        ///     OpenCVDebug.SetDebugMode(false);
        /// }
        /// </code>
        /// </example>
        /// <param name="debugMode">
        /// If true, the error log of the Native side OpenCV will be displayed via <see cref="EngineLog"/>.
        /// </param>
        /// <param name="throwException">
        /// If true, <see cref="CvException"/> is thrown instead of calling <see cref="EngineLog.LogError(object)"/>.
        /// </param>
        /// <param name="callback">
        /// Callback called when an OpenCV error occurs on the Native side.
        /// The callback is maintained even when debug mode is turned off.
        /// To clear the callback, pass null as this parameter.
        /// </param>
        public static void SetDebugMode(bool debugMode, bool throwException, Action<string> callback)
        {
            SetDebugModeInternal(debugMode, throwException, callback);
        }

        // Private Methods
        /// <summary>
        /// Internal implementation of SetDebugMode that handles the common functionality.
        /// </summary>
        private static void SetDebugModeInternal(bool debugMode, bool throwException, Action<string> callback)
        {
            OpenCVForUnity_SetDebugMode(debugMode);

            if (debugMode)
            {
                OpenCVForUnity_SetDebugLogFunc(DebugLogFunc);
                //OpenCVForUnity_DebugLogTest ();

                _throwOpenCVException = throwException;
            }
            else
            {
                OpenCVForUnity_SetDebugLogFunc(null);

                _throwOpenCVException = false;
            }

            _openCVDebugMode = debugMode;
            _openCVSetDebugModeCallback = callback;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void DebugLogDelegate(string str);

#if ENABLE_IL2CPP
        [AOT.MonoPInvokeCallback(typeof(DebugLogDelegate))]
#endif
        private static void DebugLogFunc(string str)
        {
            _openCVSetDebugModeCallback?.Invoke(str);

            if (_throwOpenCVException)
            {
                throw new CvException(str);
            }
            else
            {
                EngineLog.LogError(str);
            }
        }

        // Constants
        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // Private Methods
        [DllImport(LIBNAME)]
        private static extern void OpenCVForUnity_SetDebugMode([MarshalAs(UnmanagedType.U1)] bool flag);

        [DllImport(LIBNAME)]
        private static extern void OpenCVForUnity_SetDebugLogFunc(DebugLogDelegate func);

        [DllImport(LIBNAME)]
        private static extern void OpenCVForUnity_DebugLogTest();
    }
}
