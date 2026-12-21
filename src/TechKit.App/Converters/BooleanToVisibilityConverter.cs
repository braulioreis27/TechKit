using System.Windows;
using System.Windows.Data;
using System.Globalization;

namespace TechKit.App.Converters;

/// <summary>Converte bool para <see cref="Visibility"/>, com opção de inverter.</summary>
public sealed class BooleanToVisibilityConverter : IValueConverter
{
    /// <summary>Quando verdadeiro, inverte a lógica (true → Collapsed).</summary>
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var flag = value is true;
        if (Invert)
        {
            flag = !flag;
        }

        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is Visibility visibility
        && (Invert ? visibility != Visibility.Visible : visibility == Visibility.Visible);
}
