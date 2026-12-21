using System.Globalization;

namespace CouchContestant.Converters;

public class ScoreConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string text && text.TrimStart().StartsWith("-"))
        {
            return Colors.Red;
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
