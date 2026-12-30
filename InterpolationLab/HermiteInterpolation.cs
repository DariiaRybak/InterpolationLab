using System;
using System.Collections.Generic;

namespace InterpolationLab
{
    public sealed class HermiteInterpolation : Interpolation
    {
        public override double Calculate(
            IReadOnlyList<PointD> points,
            double x)
        {
            if (points == null || points.Count < 2)
            {
                throw new ArgumentException(
                    "Для інтерполяції потрібно щонайменше дві точки.");
            }

            for (int i = 0; i < points.Count - 1; i++)
            {
                PointD left = points[i];
                PointD right = points[i + 1];

                if (x >= left.X && x <= right.X)
                {
                    double deltaX = right.X - left.X;

                    if (deltaX == 0)
                    {
                        throw new ArgumentException(
                            "Координати X точок не можуть повторюватися.");
                    }

                    double t = (x - left.X) / deltaX;

                    double t2 = t * t;
                    double t3 = t2 * t;

                    double h00 = 2 * t3 - 3 * t2 + 1;
                    double h10 = t3 - 2 * t2 + t;
                    double h01 = -2 * t3 + 3 * t2;
                    double h11 = t3 - t2;

                    double leftDerivative =
                        CalculateDerivative(points, i);

                    double rightDerivative =
                        CalculateDerivative(points, i + 1);

                    return h00 * left.Y
                         + h10 * deltaX * leftDerivative
                         + h01 * right.Y
                         + h11 * deltaX * rightDerivative;
                }
            }

            throw new ArgumentException(
                "Значення X знаходиться поза межами заданих точок.");
        }

        private static double CalculateDerivative(
            IReadOnlyList<PointD> points,
            int index)
        {
            if (index == 0)
            {
                return CalculateSlope(points[0], points[1]);
            }

            if (index == points.Count - 1)
            {
                return CalculateSlope(
                    points[points.Count - 2],
                    points[points.Count - 1]);
            }

            return CalculateSlope(
                points[index - 1],
                points[index + 1]);
        }

        private static double CalculateSlope(
            PointD first,
            PointD second)
        {
            double deltaX = second.X - first.X;

            if (deltaX == 0)
            {
                throw new ArgumentException(
                    "Координати X точок не можуть повторюватися.");
            }

            return (second.Y - first.Y) / deltaX;
        }
    }
}