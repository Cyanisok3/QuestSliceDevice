using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// 4-Vector struct of int [CvType.CV_32SC4, Rect]
    /// </summary>
    public partial struct Vec4i
    {
        // Explicit Conversions
        // explicit conversion to RectInt
        public static explicit operator RectInt(in Vec4i vec)
        {
            return new RectInt(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // Public Methods
        public readonly RectInt ToRectInt() => new RectInt(Item1, Item2, Item3, Item4);
    }
}
