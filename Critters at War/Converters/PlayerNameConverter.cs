using System;
using System.Globalization;
using System.Windows.Data;

namespace Critters_at_War.Converters
{
    public class PlayerNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isFirstPlayer)
            {
                return isFirstPlayer ? "Перший гравець" : "Другий гравець";
            }
            return "Невідомий гравець";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 