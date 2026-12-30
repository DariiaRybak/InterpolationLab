using System.Collections.Generic;

namespace InterpolationLab
{
    public abstract class Interpolation
    {
        public abstract double Calculate(
            IReadOnlyList<PointD> points,
            double x);
    }
}