using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace BicycleDrive
{
    /// <summary>
    /// Логика взаимодействия для App.xaml.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Выполняется при запуске: устанавливает русскую культуру,
        /// чтобы цены отображались в рублях, а даты — в формате дд.мм.гггг.
        /// </summary>
        /// <param name="e">Аргументы события запуска.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            var ru = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentCulture = ru;
            Thread.CurrentThread.CurrentUICulture = ru;

            // Заставляем все биндинги WPF форматировать по русской культуре
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(ru.IetfLanguageTag)));

            base.OnStartup(e);
        }
    }
}