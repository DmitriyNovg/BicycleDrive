using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BicycleDrive;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер цвета фона карточки товара:
    /// серый (#D3D3D3) — товара нет на складе;
    /// #483D8B — скидка больше 15%;
    /// белый — в остальных случаях.
    /// </summary>
    public class ProductRowBackgroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует объект товара в кисть фона строки.
        /// </summary>
        /// <param name="value">Объект Product.</param>
        /// <param name="targetType">Тип цели.</param>
        /// <param name="parameter">Параметр.</param>
        /// <param name="culture">Культура.</param>
        /// <returns>Кисть фона.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var p = value as Product;
            if (p == null) return Brushes.White;
            if (p.QuantityInStock == 0)
                return new SolidColorBrush(Color.FromRgb(0xD3, 0xD3, 0xD3));
            if (p.DiscountPercent > 15)
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));
            return Brushes.White;
        }

        /// <summary>Обратное преобразование не поддерживается.</summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}