using System;
using System.Globalization;
using System.Windows.Data;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер: возвращает true, если скидка превышает 15%.
    /// Используется в триггерах стилей DataGrid для выделения строк.
    /// </summary>
    public class DiscountToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует процент скидки в логическое значение.
        /// </summary>
        /// <param name="value">Процент скидки.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Дополнительный параметр.</param>
        /// <param name="culture">Культура.</param>
        /// <returns>True, если скидка больше 15%.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is int discount && discount > 15;
        }

        /// <summary>Обратное преобразование не реализовано.</summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}