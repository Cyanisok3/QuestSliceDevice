using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class TermCriteria
    {

        /// <remarks>
        /// Termination criteria for iterative algorithms.
        /// </remarks>
        /// <param name="type">
        /// the type of termination criteria: COUNT, EPS or COUNT + EPS.
        /// </param>
        /// <param name="maxCount">
        /// the maximum number of iterations/elements.
        /// </param>
        /// <param name="epsilon">
        /// the desired accuracy.
        /// </param>
        public TermCriteria(in Vec3d vals)
        {
            set(vals);
        }

        public void set(in Vec3d vals)
        {

            type = (int)vals.Item1;
            maxCount = (int)vals.Item2;
            epsilon = vals.Item3;

        }

        public Vec3d cloneAsVec3d()
        {
            return new Vec3d(type, maxCount, epsilon);
        }

        // explicit conversion to Vec3d
        public static explicit operator Vec3d(TermCriteria termCriteria)
        {
            return new Vec3d(termCriteria.type, termCriteria.maxCount, termCriteria.epsilon);
        }

        public Vec3d ToVec3d() => new Vec3d(type, maxCount, epsilon);

    }
}
