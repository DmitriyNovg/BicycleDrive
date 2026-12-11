using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BicycleDrive.Converters
{
    /// <summary>
    /// Конвертер имени файла изображения в BitmapImage.
    /// При отсутствии или недоступности файла возвращает заглушку picture.png.
    /// </summary>
    public class ImagePathConverter : IValueConverter
    {
        /// <summary>URI картинки-заглушки из ресурсов.</summary>
        private static readonly Uri Placeholder =
            new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute);

        /// <summary>
        /// Преобразует имя файла в изображение, либо в заглушку.
        /// </summary>
        /// <param name="value">Имя файла из БД.</param>
        /// <param name="targetType">Тип цели.</param>
        /// <param name="parameter">Параметр.</param>
        /// <param name="culture">Культура.</param>
        /// <returns>BitmapImage (реальное фото или заглушка).</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string fileName = value as string;
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                try
                {
                    return new BitmapImage(new Uri($"pack://application:,,,/Images/{fileName}", UriKind.Absolute));
                }
                catch (Exception)
                {
                    // Файл не найден — используем заглушку
                }
            }
            return new BitmapImage(Placeholder);
        }

        /// <summary>Обратное преобразование не поддерживается.</summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}