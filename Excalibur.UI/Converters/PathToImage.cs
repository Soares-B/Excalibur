
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.IO;
using System.Globalization;

namespace Excalibur.UI.Converters;

public class PathToBitmapConverter : IValueConverter
{
	public object? Convert(
		object? value,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		if (value is not string)
			return null;

		string path = (string)value;

		if (!File.Exists(path))
			return null;

		return new Bitmap(path);
	}

	public object? ConvertBack(
		object? value,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
