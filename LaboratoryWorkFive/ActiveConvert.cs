using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace LaboratoryWorkFive;

public class ActiveConvert : IValueConverter
{
    public static readonly ActiveConvert Instance = new ActiveConvert();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b)
        {
            return b ? "Выключить " + parameter : "Включить " + parameter;
        }

        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return null;
    }
}