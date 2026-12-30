using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace InterpolationLab
{
    public static class InterpolationTests
    {
        public static void Run()
        {
            const double tolerance = 0.000000001;

            List<PointD> points = new List<PointD>
            {
                new PointD(0, 0),
                new PointD(0.7, 1.2),
                new PointD(2.1, -0.5),
                new PointD(4, 0.3)
            };

            Interpolation[] methods =
            {
                new LinearInterpolation(),
                new HermiteInterpolation()
            };

            foreach (Interpolation method in methods)
            {
                foreach (PointD point in points)
                {
                    double result =
                        method.Calculate(points, point.X);

                    if (Math.Abs(result - point.Y) > tolerance)
                    {
                        throw new InvalidOperationException(
                            "Інтерполяція не проходить через опорну точку.");
                    }
                }
            }

            CheckDuplicateX();

            Debug.WriteLine(
                "Перевірки інтерполяції пройдено.");
        }

        private static void CheckDuplicateX()
        {
            List<PointD> duplicatePoints =
                new List<PointD>
                {
                    new PointD(0, 0),
                    new PointD(0, 1)
                };

            Interpolation[] methods =
            {
                new LinearInterpolation(),
                new HermiteInterpolation()
            };

            foreach (Interpolation method in methods)
            {
                bool rejected = false;

                try
                {
                    method.Calculate(duplicatePoints, 0);
                }
                catch (ArgumentException)
                {
                    rejected = true;
                }

                if (!rejected)
                {
                    throw new InvalidOperationException(
                        "Повторювані X повинні викликати помилку.");
                }
            }
        }
    }
}