using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Range
    {

        public Range(in (int start, int end) vals)
        {
            set(vals);
        }

        public void set(in (int start, int end) vals)
        {
            start = vals.start;
            end = vals.end;
        }

        public static (int start, int end) allAsValueTuple()
        {
            return (int.MinValue, int.MaxValue);

        }

        public (int start, int end) intersectionAsValueTuple(in (int start, int end) r1)
        {
            (int start, int end) r = (Math.Max(r1.start, start), Math.Min(r1.end, end));
            r.end = Math.Max(r.end, r.start);
            return r;
        }

        public (int start, int end) shiftAsValueTuple(int delta)
        {
            return (start + delta, end + delta);
        }

        public (int start, int end) cloneAsValueTuple()
        {
            return (start, end);
        }

        // explicit conversion to ValueTuple<int, int>
        public static explicit operator (int start, int end)(Range range)
        {
            return (range.start, range.end);
        }

        // explicit conversion from ValueTuple<int, int>
        public static explicit operator Range(in (int start, int end) valueTuple)
        {
            return new Range(valueTuple);
        }

        public (int start, int end) ToValueTuple() => (start, end);

    }
}
