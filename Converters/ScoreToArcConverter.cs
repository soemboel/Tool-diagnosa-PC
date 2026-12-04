using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace ToolDiagnosaPC.Converters
{
    public sealed class ScoreToArcConverter : IValueConverter
    {
        private const double Center = 60;
        private const double Radius = 51;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var score = 0d;
            if (value != null)
            {
                double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out score);
            }

            score = Math.Max(0, Math.Min(100, score));
            var sweep = score >= 100 ? 359.99 : score * 3.6;
            var start = new Point(Center, Center - Radius);
            var angle = (sweep - 90) * Math.PI / 180;
            var end = new Point(
                Center + Radius * Math.Cos(angle),
                Center + Radius * Math.Sin(angle));

            var figure = new PathFigure
            {
                StartPoint = start,
                IsClosed = false,
                IsFilled = false
            };

            figure.Segments.Add(new ArcSegment
            {
                Point = end,
                Size = new Size(Radius, Radius),
                IsLargeArc = sweep > 180,
                SweepDirection = SweepDirection.Clockwise
            });

            var geometry = new PathGeometry();
            geometry.Figures.Add(figure);
            geometry.Freeze();
            return geometry;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
