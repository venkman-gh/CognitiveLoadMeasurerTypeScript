using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class MaxCountToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int count = (int)value;
            int max = int.Parse(parameter.ToString());
            return count < max;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

}
