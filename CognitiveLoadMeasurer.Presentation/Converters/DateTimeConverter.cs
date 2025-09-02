using CognitiveLoadMeasurer.Domain.Models;
using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class DateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                // Convert the UTC time to local time before formatting
                return dateTime.ToLocalTime().ToString("MM/dd/yyyy HH:mm:ss", culture);
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
