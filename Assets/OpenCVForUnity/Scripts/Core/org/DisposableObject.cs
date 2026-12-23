using System;

namespace OpenCVForUnity
{
    /// <summary>
    /// Base class for disposable OpenCV wrapper types implementing the standard dispose pattern.
    /// </summary>
    public abstract class DisposableObject : IDisposable
    {
        // Public Properties
        public bool IsDisposed { get; protected set; }

        public bool IsEnabledDispose { get; set; }

        // Constructors
        /// <summary>
        /// Initializes a new instance with dispose enabled.
        /// </summary>
        protected DisposableObject()
            : this(true)
        {
        }

        /// <summary>
        /// Initializes a new instance.
        /// </summary>
        /// <param name="isEnabledDispose">Whether <see cref="Dispose"/> releases resources.</param>
        protected DisposableObject(bool isEnabledDispose)
        {
            IsEnabledDispose = isEnabledDispose;
            IsDisposed = false;
        }

        // Public Methods
        /// <summary>
        /// Releases resources used by this object.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Throws <see cref="ObjectDisposedException"/> if this object has been disposed.
        /// </summary>
        public void ThrowIfDisposed()
        {
            if (IsDisposed)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }

        /// <summary>
        /// Returns the native pointer, or throws <see cref="CoreModule.CvException"/> if it is zero.
        /// </summary>
        /// <param name="ptr">Native pointer to validate.</param>
        /// <returns>The validated native pointer.</returns>
        public static IntPtr ThrowIfNullIntPtr(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero)
            {
                throw new CoreModule.CvException("An error occurred on the C++ side, causing the class initialization to fail.Enclose the point where the error occurs in Utils.setDebugMode() method, and the error on the C++ side will be displayed on the console.");
            }

            return ptr;
        }

        // Protected Methods
        protected virtual void Dispose(bool disposing)
        {
            if (!IsDisposed)
            {
                if (disposing)
                {
                }

                IsDisposed = true;
            }
        }

        ~DisposableObject()
        {
            Dispose(false);
        }
    }
}
