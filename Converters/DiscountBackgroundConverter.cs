using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер, который возвращает цвет фона #483D8B, если скидка превышает 15%,
    /// иначе возвращает основной цвет фона #FFFFFF.
    /// Используется для визуального акцентирования товаров с высокой скидкой.
    /// </summary>
    public class DiscountBackgroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение скидки в цвет фона.
        /// </summary>
        /// <param name="value">Значение скидки в процентах (int).</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Дополнительный параметр (не используется).</param>
        /// <param name="culture">Культура (не используется).</param>
        /// <returns>Кисть цвета #483D8B при скидке > 15%, иначе #FFFFFF.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int discount && discount > 15)
            {
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));
            }
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
        }

        /// <summary>
        /// Обратное преобразование не реализовано.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}