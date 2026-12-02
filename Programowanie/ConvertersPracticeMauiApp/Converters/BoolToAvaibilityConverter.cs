using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ConvertersPracticeMauiApp.Converters
{
    public class BoolToAvaibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null
                || value is not bool isAvaible)
                return Binding.DoNothing;

            isAvaible = (bool)value;
            string isAvaibleText = string.Empty;

            if (isAvaible)
                isAvaibleText = "Dostępna";
            else
                isAvaibleText = "Wypożyczona";

            return isAvaibleText;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
