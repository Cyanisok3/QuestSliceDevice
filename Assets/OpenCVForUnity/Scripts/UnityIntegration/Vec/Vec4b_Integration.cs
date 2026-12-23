using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// 4-Vector struct of byte [CvType.CV_8UC4]
    /// </summary>
    public partial struct Vec4b
    {
        // Explicit Conversions
        // explicit conversion to Color32
        public static explicit operator Color32(in Vec4b vec)
        {
            return new Color32(vec.Item1, vec.Item2, vec.Item3, vec.Item4);
        }

        // Public Methods
        public readonly Color32 ToColor32() => new Color32(Item1, Item2, Item3, Item4);
    }
}
