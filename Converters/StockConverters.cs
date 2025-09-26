using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace UaiDasTpn3Pt2.Converters;

public class StockStatusConverter : IMultiValueConverter
{
    public static readonly StockStatusConverter Instance = new();

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count != 2 || values[0] is not bool isOutOfStock || values[1] is not bool isLowStock)
        {
            return Brushes.Transparent;
        }

        if (isOutOfStock)
        {
            return Brush.Parse("#FEE2E2"); // Light red background
        }

        if (isLowStock)
        {
            return Brush.Parse("#FEF3C7"); // Light yellow background
        }

        return Brush.Parse("#D1FAE5"); // Light green background
    }
}

public class StockTextColorConverter : IMultiValueConverter
{
    public static readonly StockTextColorConverter Instance = new();

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count != 2 || values[0] is not bool isOutOfStock || values[1] is not bool isLowStock)
        {
            return Brush.Parse("#6B7280");
        }

        if (isOutOfStock)
        {
            return Brush.Parse("#DC2626"); // Red text
        }

        if (isLowStock)
        {
            return Brush.Parse("#D97706"); // Orange text
        }

        return Brush.Parse("#059669"); // Green text
    }
}
