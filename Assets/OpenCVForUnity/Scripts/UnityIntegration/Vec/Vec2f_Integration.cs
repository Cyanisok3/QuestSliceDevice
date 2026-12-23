using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// 2-Vector struct of float [CvType.CV_32FC2]
    /// </summary>
    public partial struct Vec2f
    {
        // Explicit Conversions
        // explicit conversion to Vector2
        public static explicit operator Vector2(in Vec2f vec)
        {
            return new Vector2(vec.Item1, vec.Item2);
        }

        // Public Methods
        public readonly Vector2 ToVector2() => new Vector2(Item1, Item2);
    }
}
