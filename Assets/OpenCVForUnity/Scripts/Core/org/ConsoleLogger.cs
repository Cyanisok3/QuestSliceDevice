using System;

namespace OpenCVForUnity
{
    /// <summary>
    /// Default <see cref="ILogger"/> implementation that writes to the standard console streams.
    /// </summary>
    internal sealed class ConsoleLogger : ILogger
    {
        // Public Methods
        /// <summary>
        /// Writes a message to the standard output.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void Log(object message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// Writes a warning message to the standard output.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogWarning(object message)
        {
            Console.WriteLine("[Warning] " + message);
        }

        /// <summary>
        /// Writes an error message to the standard error stream.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogError(object message)
        {
            Console.Error.WriteLine(message);
        }

        /// <summary>
        /// Writes an exception to the standard error stream.
        /// </summary>
        /// <param name="exception">Exception to log.</param>
        public void LogException(Exception exception)
        {
            Console.Error.WriteLine(exception);
        }
    }
}
