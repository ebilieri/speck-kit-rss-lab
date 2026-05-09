using System;
using System.Globalization;

namespace RssReader.Presentation.Converters;

public sealed class StringNotNullOrEmptyConverter : IValueConverter
{
	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return value is string text && !string.IsNullOrWhiteSpace(text);
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
