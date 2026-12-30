using System;
using System.Collections.Generic;

namespace InterpolationLab
{
    public sealed class LinearInterpolation : Interpolation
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

                    return left.Y + t * (right.Y - left.Y);
                }
            }

            throw new ArgumentException(
                "Значення X знаходиться поза межами заданих точок.");
        }
    }
}