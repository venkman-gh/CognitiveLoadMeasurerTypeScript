using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class TimeSpanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                // Get hours, minutes, and seconds from the TimeSpan
                int hours = timeSpan.Hours;
                int minutes = timeSpan.Minutes;
                int seconds = timeSpan.Seconds;

                // Get the microseconds part from the ticks
                int microseconds = (int)((timeSpan.Ticks % TimeSpan.TicksPerSecond) / 10); // 1 tick = 100 nanoseconds, so divide by 10 for microseconds

                // Format the output as "hh:mm:ss:microseconds"
                return $"{hours:D2}:{minutes:D2}:{seconds:D2}:{microseconds:D2}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
