using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace LaboratoryWorkFive;

public class NumberConvert : IValueConverter
{
    public static readonly NumberConvert Instance = new NumberConvert();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            null => 0,
            int or double or byte or decimal => System.Convert.ToDouble(value),
            _ => 0
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            null => 0,
            int or double or byte or decimal => System.Convert.ToDouble(value),
            _ => 0
        };
    }
}