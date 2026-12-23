using System;
using System.Collections.Generic;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class KeyPoint
    {

        /// <param name="x">
        /// x-coordinate of the keypoint
        /// </param>
        /// <param name="y">
        /// y-coordinate of the keypoint
        /// </param>
        /// <param name="_size">
        /// keypoint diameter
        /// </param>
        /// <param name="_angle">
        /// keypoint orientation
        /// </param>
        /// <param name="_response">
        /// keypoint detector response on the keypoint (that is, strength of the keypoint)
        /// </param>
        /// <param name="_octave">
        /// pyramid octave in which the keypoint has been detected
        /// </param>
        /// <param name="_class_id">
        /// object id
        /// </param>
        public KeyPoint(in (float x, float y, float size, float angle, float response, float octave, float class_id) vals)
        {
            pt = new Point(vals.x, vals.y);
            size = vals.size;
            angle = vals.angle;
            response = vals.response;
            octave = (int)vals.octave;
            class_id = (int)vals.class_id;
        }

        // explicit conversion to ValueTuple<float, float, float, float, float, float, float>
        public static explicit operator (float x, float y, float size, float angle, float response, float octave, float class_id)(KeyPoint keypoint)
        {
            return ((float)keypoint.pt.x, (float)keypoint.pt.y, keypoint.size, keypoint.angle, keypoint.response, keypoint.octave, keypoint.class_id);
        }

        // explicit conversion from ValueTuple<float, float, float, float, float, float, float>
        public static explicit operator KeyPoint(in (float x, float y, float size, float angle, float response, float octave, float class_id) valueTuple)
        {
            return new KeyPoint((valueTuple.x, valueTuple.y, valueTuple.size, valueTuple.angle, valueTuple.response, valueTuple.octave, valueTuple.class_id));
        }

        public (float x, float y, float size, float angle, float response, float octave, float class_id) ToValueTuple() => ((float)pt.x, (float)pt.y, size, angle, response, octave, class_id);

    }
}
