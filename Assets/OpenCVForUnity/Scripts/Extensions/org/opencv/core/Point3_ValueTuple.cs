using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Point3
    {

        public Point3(in (double x, double y, double z) vals)
            : this()
        {
            set(vals);
        }

        public void set(in (double x, double y, double z) vals)
        {
            x = vals.x;
            y = vals.y;
            z = vals.z;
        }

        public (double x, double y, double z) cloneAsValueTuple()
        {
            return (x, y, z);
        }

        /// <remarks>
        /// dot product
        /// </remarks>
        public double dot(in (double x, double y, double z) p)
        {
            return x * p.x + y * p.y + z * p.z;
        }

        /// <remarks>
        /// cross product of the 2 3D points
        /// </remarks>
        public (double x, double y, double z) crossAsValueTuple(in Vec3d p)
        {
            return (y * p.Item3 - z * p.Item2, z * p.Item1 - x * p.Item3, x * p.Item2 - y * p.Item1);
        }

        /// <remarks>
        /// cross product of the 2 3D points
        /// </remarks>
        public Vec3d crossAsVec3d(in (double x, double y, double z) p)
        {
            return new Vec3d(y * p.z - z * p.y, z * p.x - x * p.z, x * p.y - y * p.x);
        }

        /// <remarks>
        /// cross product of the 2 3D points
        /// </remarks>
        public (double x, double y, double z) crossAsValueTuple(in (double x, double y, double z) p)
        {
            return (y * p.z - z * p.y, z * p.x - x * p.z, x * p.y - y * p.x);
        }

        // explicit conversion to ValueTuple<double, double, double>
        public static explicit operator (double x, double y, double z)(Point3 point3)
        {
            return (point3.x, point3.y, point3.z);
        }

        // explicit conversion from ValueTuple<double, double, double>
        public static explicit operator Point3(in (double x, double y, double z) valueTuple)
        {
            return new Point3(valueTuple);
        }

        public (double x, double y, double z) ToValueTuple() => (x, y, z);

    }
}
