using System;
using System.Collections.Generic;

namespace InterpolationLab
{
    public static class InterpolationModel
    {
        public const double StartX = 0;

        public static readonly double EndX = 2 * Math.PI;

        public static List<PointD> CreateFunctionPoints(
            double step)
        {
            if (!double.IsFinite(step) || step <= 0)
            {
                throw new ArgumentException(
                    "Крок має бути додатним числом.");
            }

            int intervals = (int)Math.Ceiling(
                (EndX - StartX) / step);

            if (intervals > 100000)
            {
                throw new ArgumentException(
                    "Крок занадто малий: буде забагато точок.");
            }

            List<PointD> points = new List<PointD>();

            for (int i = 0; i <= intervals; i++)
            {
                double x = Math.Min(
                    StartX + i * step,
                    EndX);

                double y = Math.Sin(x);

                points.Add(new PointD(x, y));
            }

            return points;
        }

        public static List<PointD> CreateInterpolatedPoints(
            Interpolation interpolation,
            IReadOnlyList<PointD> supportPoints,
            double step)
        {
            if (interpolation == null)
            {
                throw new ArgumentException(
                    "Не вибрано метод інтерполяції.");
            }

            if (supportPoints == null || supportPoints.Count < 2)
            {
                throw new ArgumentException(
                    "Потрібно щонайменше дві опорні точки.");
            }

            if (!double.IsFinite(step) || step <= 0)
            {
                throw new ArgumentException(
                    "Крок має бути додатним числом.");
            }

            for (int i = 1; i < supportPoints.Count; i++)
            {
                if (supportPoints[i].X <= supportPoints[i - 1].X)
                {
                    throw new ArgumentException(
                        "Координати X мають іти строго у зростаючому порядку.");
                }
            }

            double startX = supportPoints[0].X;
            double endX = supportPoints[supportPoints.Count - 1].X;

            int intervals = (int)Math.Ceiling(
                (endX - startX) / step);

            List<PointD> points = new List<PointD>();

            for (int i = 0; i <= intervals; i++)
            {
                double x = Math.Min(
                    startX + i * step,
                    endX);

                double y = interpolation.Calculate(
                    supportPoints,
                    x);

                points.Add(new PointD(x, y));
            }

            return points;
        }
        public static List<PointD> CalculateAbsoluteErrors(
            IReadOnlyList<PointD> referencePoints,
            IReadOnlyList<PointD> approximatedPoints)
        {
            if (referencePoints == null ||
                approximatedPoints == null ||
                referencePoints.Count != approximatedPoints.Count)
            {
                throw new ArgumentException(
                    "Неможливо обчислити похибку для цих точок.");
            }

            List<PointD> errors = new List<PointD>();

            for (int i = 0; i < referencePoints.Count; i++)
            {
                double error = Math.Abs(
                    referencePoints[i].Y -
                    approximatedPoints[i].Y);

                errors.Add(
                    new PointD(referencePoints[i].X, error));
            }

            return errors;
        }
    }
}