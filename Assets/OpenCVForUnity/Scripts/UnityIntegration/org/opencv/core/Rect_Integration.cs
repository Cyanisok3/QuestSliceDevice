using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class Rect
    {
        // explicit conversion to RectInt
        public static explicit operator RectInt(Rect rect)
        {
            return new RectInt(rect.x, rect.y, rect.width, rect.height);
        }

        public RectInt ToRectInt() => new RectInt(x, y, width, height);
    }
}
