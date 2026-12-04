using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Converters
{
    public sealed class ToneToBrushConverter : IValueConverter
    {
        private static readonly Brush Good = Frozen("#3D6E41");
        private static readonly Brush Warn = Frozen("#B46914");
        private static readonly Brush Bad = Frozen("#B83B3B");
        private static readonly Brush Info = Frozen("#3F6A78");
        private static readonly Brush Neutral = Frozen("#7C857D");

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
