using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class RoundDoubleToConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double d)
            {
                int decimals = 2; // default
                if (parameter != null && int.TryParse(parameter.ToString(), out int parsed))
                    decimals = parsed;

                return Math.Round(d, decimals).ToString($"F{decimals}", CultureInfo.InvariantCulture);
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s && double.TryParse(s, out double result))
                return result;

            return value;
        }
    }

}
