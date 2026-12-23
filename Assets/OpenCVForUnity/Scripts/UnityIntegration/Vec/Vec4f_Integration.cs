using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// 4-Vector struct of float [CvType.CV_32FC4, DMatch]
    /// </summary>
    public partial struct Vec4f
    {
        // Explicit Conversions
        // explicit conversion to Vector4
        public static explicit operator Vector4(in Vec4f vec)
        {
            return new Vector4(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // explicit conversion to Quaternion
        public static explicit operator Quaternion(in Vec4f vec)
        {
            return new Quaternion(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // explicit conversion to Color
        public static explicit operator Color(in Vec4f vec)
        {
            return new Color(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // explicit conversion to Rect
        public static explicit operator Rect(in Vec4f vec)
        {
            return new Rect(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // Public Methods
        public readonly Vector4 ToVector4() => new Vector4(Item1, Item2, Item3, Item4);

        public readonly Quaternion ToQuaternion() => new Quaternion(Item1, Item2, Item3, Item4);

        public readonly Color ToColor() => new Color(Item1, Item2, Item3, Item4);

        public readonly Rect ToRect() => new Rect(Item1, Item2, Item3, Item4);
    }
}
