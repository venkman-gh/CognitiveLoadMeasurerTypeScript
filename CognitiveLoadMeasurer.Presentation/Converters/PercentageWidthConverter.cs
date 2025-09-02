using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class PercentageWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 &&
                values[0] is double screenWidth &&
                values[1] is double appWidth)
            {
                return screenWidth * appWidth; 
            }
            return 600;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); 
        }
    }
}
