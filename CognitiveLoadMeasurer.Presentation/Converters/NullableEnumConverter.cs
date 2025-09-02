using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class NullableEnumConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // If the value is null, return "All", otherwise return the enum's name.
            return value == null ? "All" : value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // If you don't need to convert back, throw an exception.
            throw new NotImplementedException();
        }
    }
}