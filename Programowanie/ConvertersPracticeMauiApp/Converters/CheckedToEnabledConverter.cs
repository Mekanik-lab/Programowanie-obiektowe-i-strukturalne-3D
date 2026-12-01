using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class CheckedToEnabledConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not bool checkedValue || value == null)
                return Binding.DoNothing;

            return !checkedValue;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
