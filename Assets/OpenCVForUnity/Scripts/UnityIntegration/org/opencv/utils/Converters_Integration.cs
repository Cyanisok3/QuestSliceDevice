#if UNITY_6000_0_OR_NEWER

using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UnityIntegration;
using Unity.Collections;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.UtilsModule
{
    public partial class Converters
    {
        internal static void copyMatToNativeArray<T>(Mat mat, NativeArray<T> array, int length) where T : unmanaged
        {
            if (mat.isContinuous() || mat.dims() <= 2)
            {
                MatBufferUtils.CopyFromMat<T>(mat, array, length);
            }
            else
            {
                mat.get<T>(0, 0, array, length);
            }
        }

        internal static void copyNativeArrayToMat<T>(NativeArray<T> array, Mat mat, int length) where T : unmanaged
        {
            if (mat.isContinuous() || mat.dims() <= 2)
            {
                MatBufferUtils.CopyToMat<T>(array, mat, length);
            }
            else
            {
                mat.put<T>(0, 0, array, length);
            }
        }
    }
}

#endif
