using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Thrown for SourceToMat contract violations (for example, use after <see cref="IDisposable.Dispose"/>,
    /// or invalid state transitions). Expected runtime failures are reported via
    /// <see cref="SourceToMatErrorCode"/> on the error event instead.
    /// </summary>
    public class SourceToMatException : InvalidOperationException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SourceToMatException"/> class.
        /// </summary>
        public SourceToMatException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceToMatException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public SourceToMatException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceToMatException"/> class with a formatted error message.
        /// </summary>
        /// <param name="messageFormat">The composite format string that contains text intermixed with format items.</param>
        /// <param name="args">An array of objects to format.</param>
        public SourceToMatException(string messageFormat, params object[] args)
            : base(string.Format(messageFormat, args))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceToMatException"/> class with a specified error message
        /// and a reference to the inner exception that caused this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">
        /// The exception that is the cause of the current exception, or <see langword="null"/> if no inner exception is specified.
        /// </param>
        public SourceToMatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
