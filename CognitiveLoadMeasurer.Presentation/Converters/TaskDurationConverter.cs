using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class TaskDurationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan ts)
            {
                int decimals = 2; // default
                if (parameter != null && int.TryParse(parameter.ToString(), out int parsed))
                    decimals = parsed;

                string format = $"F{decimals}";

                if (ts.TotalSeconds < 60)
                {
                    return $"{ts.TotalSeconds.ToString(format, CultureInfo.InvariantCulture)} sec";
                }
                else
                {
                    return $"{(int)ts.TotalMinutes}:{ts.Seconds:D2} min";
                }
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
