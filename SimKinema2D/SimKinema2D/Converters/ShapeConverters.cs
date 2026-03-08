using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SimKinema2D.Models;

namespace SimKinema2D.Converters;

public class TypeToVisibilityConverter : IValueConverter
{
    public ObjectType TargetType { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ObjectType ot && ot == TargetType)
            return Visibility.Visible;
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class TypeToVisRect : TypeToVisibilityConverter
{
    public static TypeToVisRect Instance { get; } = new TypeToVisRect { TargetType = ObjectType.Rectangle };
}

public class TypeToVisCirc : TypeToVisibilityConverter
{
    public static TypeToVisCirc Instance { get; } = new TypeToVisCirc { TargetType = ObjectType.Circle };
}

public class RadToDiam : IValueConverter
{
    public static RadToDiam Instance { get; } = new RadToDiam();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double r) return r * 2;
        return 0.0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
