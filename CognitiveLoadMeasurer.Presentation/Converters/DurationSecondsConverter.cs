using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class DurationSecondsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan duration)
            {
                // Round to 2 decimals, drop days/hours
                return $"{duration.TotalSeconds:0.##}s";
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

}
