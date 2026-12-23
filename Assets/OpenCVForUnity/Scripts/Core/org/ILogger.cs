using System;

namespace OpenCVForUnity
{
    /// <summary>
    /// Abstraction for engine-specific log output.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Writes a log message.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void Log(object message);

        /// <summary>
        /// Writes a warning message.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogWarning(object message);

        /// <summary>
        /// Writes an error message.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogError(object message);

        /// <summary>
        /// Writes an exception.
        /// </summary>
        /// <param name="exception">Exception to log.</param>
        public void LogException(Exception exception);
    }
}
