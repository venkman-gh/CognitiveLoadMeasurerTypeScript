using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class BooleanAndConverter : IMultiValueConverter
    {

        // Used in ExperimentDetailPage to make sure the MoveUp and MoveDown buttons can only be used if the experiment hasn't started yet
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is bool first && values[1] is bool second)
            {
                return first && second;
            }
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}