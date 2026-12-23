using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class DMatch
    {

        public DMatch(in Vec4f vals)
        {
            queryIdx = (int)vals.Item1;
            trainIdx = (int)vals.Item2;
            imgIdx = (int)vals.Item3;
            distance = vals.Item4;
        }

        public bool lessThan(in Vec4f it)
        {
            return distance < it.Item4;
        }

        // explicit conversion to Vec4f
        public static explicit operator Vec4f(DMatch dMatch)
        {
            return new Vec4f(dMatch.queryIdx, dMatch.trainIdx, dMatch.imgIdx, dMatch.distance);
        }

        public Vec4f ToVec4f() => new Vec4f(queryIdx, trainIdx, imgIdx, distance);

    }
}
