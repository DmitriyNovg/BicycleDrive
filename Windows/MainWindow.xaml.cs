using System.Windows;
using System.Windows.Controls;
using BicycleDrive;

namespace BicycleDrive.Windows
{
    /// <summary>
    /// Главное окно приложения, содержащее навигационное меню и область контента (Frame).
    /// Отображает кнопки меню в зависимости от роли текущего пользователя.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Текущий авторизованный пользователь.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Инициализирует главное окно и настраивает видимость элементов меню согласно роли.
        /// </summary>
        /// <param name="currentUser">Авторизованный пользователь или объект гостя.</param>
        public MainWindow(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            SetupUI();
            NavigateToProducts();
        }

        /// <summary>
        /// Настраивает видимость кнопок меню и приветствие в зависимости от роли пользователя.
        /// </summary>
        private void SetupUI()
        {
            TxtUserName.Text = _currentUser.FullName;
            string role = _currentUser.Role?.RoleName ?? "Гость";

            // Гость и Клиент видят только товары
            BtnOrders.Visibility = (role == "Менеджер" || role == "Администратор")
                                   ? Visibility.Visible : Visibility.Collapsed;
            BtnAdmin.Visibility = (role == "Администратор")
                                  ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Переходит на страницу просмотра товаров.
        /// </summary>
        private void NavigateToProducts()
        {
            string role = _currentUser.Role?.RoleName ?? "Гость";
            MainFrame.Navigate(new Pages.ProductsPage(role));
        }

        /// <summary>
        /// Переходит на страницу просмотра заказов.
        /// Передаёт роль пользователя (требование М4).
        /// </summary>
        private void NavigateToOrders()
        {
            string role = _currentUser.Role?.RoleName ?? "Гость";
            MainFrame.Navigate(new Pages.OrdersPage(role));
        }

        /// <summary>
        /// Переходит на страницу администрирования (CRUD товаров и заказов).
        /// </summary>
        private void NavigateToAdmin()
        {
            MainFrame.Navigate(new Pages.AdminPage());
        }

        /// <summary>Обработчик нажатия кнопки "Товары".</summary>
        private void BtnProducts_Click(object sender, RoutedEventArgs e) => NavigateToProducts();

        /// <summary>Обработчик нажатия кнопки "Заказы".</summary>
        private void BtnOrders_Click(object sender, RoutedEventArgs e) => NavigateToOrders();

        /// <summary>Обработчик нажатия кнопки "Администрирование".</summary>
        private void BtnAdmin_Click(object sender, RoutedEventArgs e) => NavigateToAdmin();

        /// <summary>
        /// Обработчик нажатия кнопки "Выход". Возвращает на окно авторизации.
        /// </summary>
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Назад". Возвращает на предыдущую страницу навигации.
        /// </summary>
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
            else
            {
                MessageBox.Show("Вы находитесь на первой странице.", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}