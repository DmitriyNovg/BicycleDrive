using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер цвета текста: белый для карточек со скидкой больше 15% (тёмный фон #483D8B),
    /// чёрный — для остальных (белый фон).
    /// </summary>
    public class DiscountForegroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует процент скидки в кисть цвета текста.
        /// </summary>
        /// <param name="value">Процент скидки.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Дополнительный параметр.</param>
        /// <param name="culture">Культура.</param>
        /// <returns>Белая кисть при скидке > 15%, иначе чёрная.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is int discount && discount > 15 ? Brushes.White : Brushes.Black;
        }

        /// <summary>Обратное преобразование не реализовано.</summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}