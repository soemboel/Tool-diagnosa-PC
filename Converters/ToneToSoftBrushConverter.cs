using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Converters
{
    public sealed class ToneToSoftBrushConverter : IValueConverter
    {
        private static readonly Brush Good = Frozen("#E8F0E5");
        private static readonly Brush Warn = Frozen("#FBF2E3");
        private static readonly Brush Bad = Frozen("#F9EBEB");
        private static readonly Brush Info = Frozen("#E8EFF2");
        private static readonly Brush Neutral = Frozen("#ECEAE1");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch (value as string)
            {
                case Tone.Good:
                    return Good;
                case Tone.Warn:
                    return Warn;
                case Tone.Bad:
                    return Bad;
                case Tone.Info:
                    return Info;
                default:
                    return Neutral;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        private static Brush Frozen(string color)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            brush.Freeze();
            return brush;
        }
    }
}
