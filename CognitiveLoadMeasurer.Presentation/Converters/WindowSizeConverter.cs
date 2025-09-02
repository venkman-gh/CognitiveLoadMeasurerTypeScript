using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class WindowSizeConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 && values[0] is double width && values[1] is double height)
            {
                return $"{width} x {height}";
            }
            return "Unknown Size";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); 
        }
    }
}
