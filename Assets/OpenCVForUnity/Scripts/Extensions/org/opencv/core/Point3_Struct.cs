using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Point3
    {

        public Point3(in Vec3d vals)
            : this()
        {
            set(vals);
        }

        public void set(in Vec3d vals)
        {
            x = vals.Item1;
            y = vals.Item2;
            z = vals.Item3;
        }

        public Vec3d cloneAsVec3d()
        {
            return new Vec3d(x, y, z);
        }

        /// <remarks>
        /// dot product
        /// </remarks>
        public double dot(in Vec3d p)
        {
            return x * p.Item1 + y * p.Item2 + z * p.Item3;
        }

        /// <remarks>
        /// cross product of the 2 3D points
        /// </remarks>
        public Vec3d crossAsVec3d(in Vec3d p)
        {
            return new Vec3d(y * p.Item3 - z * p.Item2, z * p.Item1 - x * p.Item3, x * p.Item2 - y * p.Item1);
        }

        // explicit conversion to Vec3d
        public static explicit operator Vec3d(Point3 point3)
        {
            return new Vec3d(point3.x, point3.y, point3.z);
        }

        public Vec3d ToVec3d() => new Vec3d(x, y, z);

    }
}
