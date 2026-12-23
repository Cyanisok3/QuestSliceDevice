using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class DMatch
    {

        public DMatch(in (float queryIdx, float trainId, float imgIdx, float distance) vals)
        {
            queryIdx = (int)vals.queryIdx;
            trainIdx = (int)vals.trainId;
            imgIdx = (int)vals.imgIdx;
            distance = vals.distance;
        }

        public bool lessThan(in (float queryIdx, float trainId, float imgIdx, float distance) it)
        {
            return distance < it.distance;
        }

        // explicit conversion to ValueTuple<float, float, float, float>
        public static explicit operator (float queryIdx, float trainId, float imgIdx, float distance)(DMatch dMatch)
        {
            return (dMatch.queryIdx, dMatch.trainIdx, dMatch.imgIdx, dMatch.distance);
        }

        // explicit conversion from ValueTuple<float, float, float, float>
        public static explicit operator DMatch(in (float queryIdx, float trainId, float imgIdx, float distance) valueTuple)
        {
            return new DMatch(valueTuple);
        }

        public (float queryIdx, float trainId, float imgIdx, float distance) ToValueTuple() => (queryIdx, trainIdx, imgIdx, distance);

    }
}
