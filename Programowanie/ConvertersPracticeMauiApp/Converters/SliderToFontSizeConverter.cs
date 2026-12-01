using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class SliderToFontSizeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not double sliderValue
                || value == null)
                return 20.0;

            return sliderValue / 100.0 * 20.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
