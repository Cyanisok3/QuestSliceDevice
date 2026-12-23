using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class DMatch
    {
        // explicit conversion to Vector4
        public static explicit operator Vector4(DMatch dMatch)
        {
            return new Vector4(dMatch.queryIdx, dMatch.trainIdx, dMatch.imgIdx, dMatch.distance);
        }

        public Vector4 ToVector4() => new Vector4(queryIdx, trainIdx, imgIdx, distance);
    }
}
