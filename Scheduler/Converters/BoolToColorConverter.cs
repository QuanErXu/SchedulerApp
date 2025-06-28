using System.Globalization;

namespace Scheduler.Converters
{
    /// <summary>
    /// Converts boolean to color for highlighting today's date
    /// </summary>
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isToday && isToday)
            {
                return Color.FromArgb("#E3F2FD"); // Light blue background for today
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
