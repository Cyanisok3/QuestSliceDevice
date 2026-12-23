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
        public TermCriteria(in (double type, double maxCount, double epsilon) vals)
        {
            set(vals);
        }

        public void set(in (double type, double maxCount, double epsilon) vals)
        {

            type = (int)vals.type;
            maxCount = (int)vals.maxCount;
            epsilon = vals.epsilon;

        }

        public (double type, double maxCount, double epsilon) cloneAsValueTuple()
        {
            return (type, maxCount, epsilon);
        }

        // explicit conversion to ValueTuple<double, double, double>
        public static explicit operator (double type, double maxCount, double epsilon)(TermCriteria termCriteria)
        {
            return (termCriteria.type, termCriteria.maxCount, termCriteria.epsilon);
        }

        // explicit conversion from ValueTuple<double, double, double>
        public static explicit operator TermCriteria(in (double type, double maxCount, double epsilon) valueTuple)
        {
            return new TermCriteria(valueTuple);
        }

        public (double type, double maxCount, double epsilon) ToValueTuple() => (type, maxCount, epsilon);

    }
}
