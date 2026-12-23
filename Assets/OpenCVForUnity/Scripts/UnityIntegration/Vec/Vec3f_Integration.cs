using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// 3-Vector struct of float [CvType.CV_32FC3]
    /// </summary>
    public partial struct Vec3f
    {
        // Explicit Conversions
        // explicit conversion to Vector3
        public static explicit operator Vector3(in Vec3f vec)
        {
            return new Vector3(vec.Item1, vec.Item2, vec.Item3);
        }

        // Public Methods
        public readonly Vector3 ToVector3() => new Vector3(Item1, Item2, Item3);
    }
}
