using System;

namespace OpenCVForUnity
{
    /// <summary>
    /// Centralizes engine-specific log output.
    /// </summary>
    public static partial class EngineLog
    {
        // Private Fields
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static ILogger _logger = new ConsoleLogger();

        // Static Constructor
        static partial void TrySetEngineLogger();

        static EngineLog()
        {
            TrySetEngineLogger();
        }

        // Internal Methods
        internal static void SetLogger(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger), "Logger cannot be null.");
        }

        // Public Methods
        /// <summary>
        /// Writes a log message through the configured logger.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void Log(object message)
        {
            _logger.Log(message);
        }

        /// <summary>
        /// Writes a warning message through the configured logger.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogWarning(object message)
        {
            _logger.LogWarning(message);
        }

        /// <summary>
        /// Writes an error message through the configured logger.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogError(object message)
        {
            _logger.LogError(message);
        }

        /// <summary>
        /// Writes an exception through the configured logger.
        /// </summary>
        /// <param name="exception">Exception to log.</param>
        public static void LogException(Exception exception)
        {
            _logger.LogException(exception);
        }
    }
}
