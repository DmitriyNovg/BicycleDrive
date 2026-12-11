using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BicycleDrive;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер цвета текста карточки: белый на тёмно-синем фоне
    /// (скидка > 15%), чёрный в остальных случаях.
    /// </summary>
    public class ProductRowForegroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует объект товара в кисть цвета текста.
        /// </summary>
        /// <param name="value">Объект Product.</param>
        /// <param name="targetType">Тип цели.</param>
        /// <param name="parameter">Параметр.</param>
        /// <param name="culture">Культура.</param>
        /// <returns>Кисть цвета текста.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var p = value as Product;
            if (p != null && p.DiscountPercent > 15) return Brushes.White;
            return Brushes.Black;
        }

        /// <summary>Обратное преобразование не поддерживается.</summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}