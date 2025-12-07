using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace LaboratoryWorkEight.Client.Convers;

public class IntegerConvert : IValueConverter
{
    public static IntegerConvert Instance = new IntegerConvert();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int or double) return value;
        return int.TryParse((string)value, out var result) ? result : 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return int.TryParse((string)value, out var result) ? result : 0;
    }
}