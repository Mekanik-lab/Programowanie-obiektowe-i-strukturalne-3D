using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class PickerToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
                return Colors.Gray;

            string priority = value?.ToString();

            return priority switch
            {
                "Zwykły" => Colors.Gray,
                "Ważny" => Colors.Orange,
                "Pilny" => Colors.Red,
                _ => Colors.Gray
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
