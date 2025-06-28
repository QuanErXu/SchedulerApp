using System.Globalization;

namespace Scheduler.Converters
{
    /// <summary>
    /// Converts boolean to text color for current month vs other month dates
    /// </summary>
    public class BoolToTextColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isCurrentMonth && isCurrentMonth)
            {
                return Color.FromArgb("#1F2937"); // Dark text for current month
            }
            return Color.FromArgb("#9CA3AF"); // Light gray for other months
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
