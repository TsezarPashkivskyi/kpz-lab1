using System;
using System.Globalization;
using System.Windows.Data;

namespace Critters_at_War.Converters
{
    public class MultiplyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return 0;

            double number;
            double multiplier;

            if (!double.TryParse(value.ToString(), out number) || 
                !double.TryParse(parameter.ToString(), out multiplier))
                return 0;

            return number * multiplier;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}