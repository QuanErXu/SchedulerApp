using System.Globalization;

namespace Scheduler.Converters
{
    /// <summary>
    /// Converts boolean to color for highlighting current hour
    /// </summary>
    public class BoolToCurrentHourColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isCurrentHour && isCurrentHour)
            {
                return Color.FromArgb("#3B82F6"); // Blue color for current hour
            }
            return Color.FromArgb("#6B7280"); // Gray color for other hours
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
