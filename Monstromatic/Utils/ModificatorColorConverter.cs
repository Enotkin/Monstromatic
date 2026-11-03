using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Monstromatic.Utils;

/// <summary>
/// Конвертер для цвета значения навыка (int Modificator).
/// Если значение выше базового — фиолетовый, ниже — светло-красный,
/// без изменений — обычный белый цвет.
/// </summary>
public class ModificatorColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            int modificator when modificator > 0 => Brushes.MediumPurple,
            int modificator when modificator < 0 => Brushes.LightCoral,
            _ => Brushes.White
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack не поддерживается для ModificatorColorConverter.");
    }
}
