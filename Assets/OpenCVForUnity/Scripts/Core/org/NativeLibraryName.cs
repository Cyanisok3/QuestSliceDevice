namespace OpenCVForUnity
{
    /// <summary>
    /// Centralizes the native OpenCV library name used by DllImport.
    /// </summary>
    public static class NativeLibraryName
    {
        // Constants
        public const string LIBNAME =
#if (UNITY_IOS || UNITY_VISIONOS || UNITY_WEBGL) && !UNITY_EDITOR
            "__Internal";
#else
            "opencvforunity";
#endif
    }
}
