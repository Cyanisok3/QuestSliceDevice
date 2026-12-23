using System;

namespace OpenCVForUnity
{
    /// <summary>
    /// Base class for OpenCV C++ wrapper objects that hold a native pointer in <see cref="_nativeObj"/>.
    /// </summary>
    public abstract class DisposableOpenCVObject : DisposableObject
    {
        // Internal Fields
        internal IntPtr _nativeObj;

        // Constructors
        /// <summary>
        /// Initializes a new instance with a zero native pointer and dispose enabled.
        /// </summary>
        protected DisposableOpenCVObject()
            : this(true)
        {
        }

        /// <summary>
        /// Initializes a new instance with the specified native pointer and dispose enabled.
        /// </summary>
        /// <param name="ptr">Native OpenCV object pointer.</param>
        protected DisposableOpenCVObject(IntPtr ptr)
            : this(ptr, true)
        {
        }

        /// <summary>
        /// Initializes a new instance with a zero native pointer.
        /// </summary>
        /// <param name="isEnabledDispose">Whether <see cref="DisposableObject.Dispose"/> releases resources.</param>
        protected DisposableOpenCVObject(bool isEnabledDispose)
            : this(IntPtr.Zero, isEnabledDispose)
        {
        }

        /// <summary>
        /// Initializes a new instance with the specified native pointer.
        /// </summary>
        /// <param name="ptr">Native OpenCV object pointer.</param>
        /// <param name="isEnabledDispose">Whether <see cref="DisposableObject.Dispose"/> releases resources.</param>
        protected DisposableOpenCVObject(IntPtr ptr, bool isEnabledDispose)
            : base(isEnabledDispose)
        {
            _nativeObj = ptr;
        }

        // Protected Methods
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing)
                {
                }

                _nativeObj = IntPtr.Zero;
            }
            finally
            {
                base.Dispose(disposing);
            }
        }
    }
}
