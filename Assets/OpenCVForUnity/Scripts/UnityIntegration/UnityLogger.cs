using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration
{
    /// <summary>
    /// Unity <see cref="Debug"/> log output implementation of <see cref="ILogger"/>.
    /// </summary>
    internal sealed class UnityLogger : ILogger
    {
        // Public Methods
        /// <summary>
        /// Writes a message to the Unity console.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void Log(object message)
        {
            Debug.Log(message);
        }

        /// <summary>
        /// Writes a warning message to the Unity console.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogWarning(object message)
        {
            Debug.LogWarning(message);
        }

        /// <summary>
        /// Writes an error message to the Unity console.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public void LogError(object message)
        {
            Debug.LogError(message);
        }

        /// <summary>
        /// Writes an exception to the Unity console.
        /// </summary>
        /// <param name="exception">Exception to log.</param>
        public void LogException(Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
