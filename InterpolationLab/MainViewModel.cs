using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace InterpolationLab
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private double sourceStep = 0.5;
        private double resultStep = 0.02;

        private bool showSourceData = true;
        private bool showLinear = true;
        private bool showHermite = true;
        private bool showReference = true;

        private string errorMessage = "";

        private PointCollection supportPoints =
            new PointCollection();

        private PointCollection linearPoints =
            new PointCollection();

        private PointCollection hermitePoints =
            new PointCollection();

        private PointCollection referencePoints =
            new PointCollection();

        private PointCollection linearErrorPoints =
            new PointCollection();

        private PointCollection hermiteErrorPoints =
            new PointCollection();

        private string maxLinearError = "";
        private string maxHermiteError = "";

        public double SourceStep
        {
            get => sourceStep;
            set
            {
                sourceStep = value;
                OnPropertyChanged();
            }
        }

        public double ResultStep
        {
            get => resultStep;
            set
            {
                resultStep = value;
                OnPropertyChanged();
            }
        }

        public bool ShowSourceData
        {
            get => showSourceData;
            set
            {
                showSourceData = value;
                OnPropertyChanged();
            }
        }

        public bool ShowLinear
        {
            get => showLinear;
            set
            {
                showLinear = value;
                OnPropertyChanged();
            }
        }

        public bool ShowHermite
        {
            get => showHermite;
            set
            {
                showHermite = value;
                OnPropertyChanged();
            }
        }

        public bool ShowReference
        {
            get => showReference;
            set
            {
                showReference = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                errorMessage = value;
                OnPropertyChanged();
            }
        }

        public PointCollection SupportPoints
        {
            get => supportPoints;
            private set
            {
                supportPoints = value;
                OnPropertyChanged();
            }
        }

        public PointCollection LinearPoints
        {
            get => linearPoints;
            private set
            {
                linearPoints = value;
                OnPropertyChanged();
            }
        }

        public PointCollection HermitePoints
        {
            get => hermitePoints;
            private set
            {
                hermitePoints = value;
                OnPropertyChanged();
            }
        }

        public PointCollection ReferencePoints
        {
            get => referencePoints;
            private set
            {
                referencePoints = value;
                OnPropertyChanged();
            }
        }

        public PointCollection LinearErrorPoints
        {
            get => linearErrorPoints;
            private set
            {
                linearErrorPoints = value;
                OnPropertyChanged();
            }
        }

        public PointCollection HermiteErrorPoints
        {
            get => hermiteErrorPoints;
            private set
            {
                hermiteErrorPoints = value;
                OnPropertyChanged();
            }
        }

        public string MaxLinearError
        {
            get => maxLinearError;
            private set
            {
                maxLinearError = value;
                OnPropertyChanged();
            }
        }

        public string MaxHermiteError
        {
            get => maxHermiteError;
            private set
            {
                maxHermiteError = value;
                OnPropertyChanged();
            }
        }

        public ICommand BuildCommand { get; }

        public MainViewModel()
        {
#if DEBUG
            InterpolationTests.Run();
#endif

            BuildCommand = new RelayCommand(BuildCurves);

            BuildCurves();
        }

        private void BuildCurves()
        {
            ErrorMessage = "";

            if (!double.IsFinite(SourceStep) || SourceStep <= 0)
            {
                ErrorMessage =
                    "Крок h₁ має бути додатним числом.";

                return;
            }

            if (!double.IsFinite(ResultStep) || ResultStep <= 0)
            {
                ErrorMessage =
                    "Крок h₂ має бути додатним числом.";

                return;
            }

            if (ResultStep >= SourceStep)
            {
                ErrorMessage =
                    "Крок h₂ має бути меншим за крок h₁.";

                return;
            }

            try
            {
                List<PointD> supportData =
                    InterpolationModel.CreateFunctionPoints(
                        SourceStep);

                List<PointD> referenceData =
                    InterpolationModel.CreateFunctionPoints(
                        ResultStep);

                Interpolation[] methods =
                {
                    new LinearInterpolation(),
                    new HermiteInterpolation()
                };

                List<PointD>[] interpolatedCurves =
                    new List<PointD>[methods.Length];

                for (int i = 0; i < methods.Length; i++)
                {
                    interpolatedCurves[i] =
                        InterpolationModel.CreateInterpolatedPoints(
                            methods[i],
                            supportData,
                            ResultStep);
                }

                SupportPoints =
                    ConvertToScreenPoints(supportData);

                LinearPoints =
                    ConvertToScreenPoints(
                        interpolatedCurves[0]);

                HermitePoints =
                    ConvertToScreenPoints(
                        interpolatedCurves[1]);

                ReferencePoints =
                    ConvertToScreenPoints(referenceData);

                List<PointD> linearErrors =
                    InterpolationModel.CalculateAbsoluteErrors(
                        referenceData,
                        interpolatedCurves[0]);

                List<PointD> hermiteErrors =
                    InterpolationModel.CalculateAbsoluteErrors(
                        referenceData,
                        interpolatedCurves[1]);

                double maxError = Math.Max(
                    GetMaximumY(linearErrors),
                    GetMaximumY(hermiteErrors));

                LinearErrorPoints =
                    ConvertErrorToScreenPoints(
                        linearErrors,
                        maxError);

                HermiteErrorPoints =
                    ConvertErrorToScreenPoints(
                        hermiteErrors,
                        maxError);

                MaxLinearError =
                    $"Макс. похибка лінійної: {GetMaximumY(linearErrors):F6}";

                MaxHermiteError =
                    $"Макс. похибка Ерміта: {GetMaximumY(hermiteErrors):F6}";
            }
            catch (ArgumentException exception)
            {
                ErrorMessage = exception.Message;
            }
        }

        private PointCollection ConvertToScreenPoints(
            IReadOnlyList<PointD> points)
        {
            const double canvasWidth = 700;
            const double canvasHeight = 400;
            const double margin = 40;

            const double minY = -1.2;
            const double maxY = 1.2;

            double graphWidth =
                canvasWidth - 2 * margin;

            double graphHeight =
                canvasHeight - 2 * margin;

            double xRange =
                InterpolationModel.EndX -
                InterpolationModel.StartX;

            PointCollection screenPoints =
                new PointCollection();

            foreach (PointD point in points)
            {
                double screenX = margin +
                    (point.X - InterpolationModel.StartX) /
                    xRange * graphWidth;

                double screenY = canvasHeight - margin -
                    (point.Y - minY) /
                    (maxY - minY) * graphHeight;

                screenPoints.Add(
                    new Point(screenX, screenY));
            }

            return screenPoints;
        }

        private static double GetMaximumY(
            IReadOnlyList<PointD> points)
        {
            double maximum = 0;

            foreach (PointD point in points)
            {
                if (point.Y > maximum)
                {
                    maximum = point.Y;
                }
            }

            return maximum;
        }

        private PointCollection ConvertErrorToScreenPoints(
            IReadOnlyList<PointD> points,
            double maxError)
        {
            const double canvasWidth = 700;
            const double canvasHeight = 180;
            const double margin = 40;

            if (maxError <= 0)
            {
                maxError = 1;
            }

            double graphWidth =
                canvasWidth - 2 * margin;

            double graphHeight =
                canvasHeight - 2 * margin;

            double xRange =
                InterpolationModel.EndX -
                InterpolationModel.StartX;

            PointCollection screenPoints =
                new PointCollection();

            foreach (PointD point in points)
            {
                double screenX = margin +
                    (point.X - InterpolationModel.StartX) /
                    xRange * graphWidth;

                double screenY = canvasHeight - margin -
                    point.Y / maxError * graphHeight;

                screenPoints.Add(
                    new Point(screenX, screenY));
            }

            return screenPoints;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}