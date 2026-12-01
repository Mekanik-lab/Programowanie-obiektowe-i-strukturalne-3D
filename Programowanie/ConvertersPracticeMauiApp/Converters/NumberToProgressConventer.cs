using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class NumberToProgressConventer : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
                return 0.0;

            double progress = (double)value / 20.0;
            return progress;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
