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
        public KeyPoint(in Vec7f vals)
        {
            pt = new Point(vals.Item1, vals.Item2);
            size = vals.Item3;
            angle = vals.Item4;
            response = vals.Item5;
            octave = (int)vals.Item6;
            class_id = (int)vals.Item7;
        }

        // explicit conversion to Vec7f
        public static explicit operator Vec7f(KeyPoint keypoint)
        {
            return new Vec7f((float)keypoint.pt.x, (float)keypoint.pt.y, keypoint.size, keypoint.angle, keypoint.response, keypoint.octave, keypoint.class_id);
        }

        public Vec7f ToVec7f() => new Vec7f((float)pt.x, (float)pt.y, size, angle, response, octave, class_id);

    }
}
