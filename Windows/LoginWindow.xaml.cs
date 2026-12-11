using System;
using System.Data;
using System.Linq;
using System.Data.Entity;
using System.Windows;

namespace BicycleDrive.Windows
{
    /// <summary>
    /// Окно авторизации пользователя в системе "ВелосипедДрайв".
    /// Позволяет войти по логину/паролю из БД или продолжить как гость.
    /// </summary>
    public partial class LoginWindow : Window
    {
        /// <summary>
        /// Инициализирует новый экземпляр окна входа.
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Войти". 
        /// Проверяет учётные данные через Entity Framework и открывает главное окно с соответствующей ролью.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                TxtError.Text = "Заполните все поля.";
                return;
            }

            try
            {
                using (var db = new BicycleDriveEntities()) // ← имя контекста после генерации EDM
                {
                    // Поиск пользователя по логину и паролю
                    var user = db.Users
                                 .FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user != null)
                    {
                        // Успешная авторизация — открываем главное окно
                        var mainWindow = new MainWindow(user);
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        TxtError.Text = "Неверный логин или пароль.";
                    }
                }
            }
            catch (Exception ex)
            {
                TxtError.Text = $"Ошибка подключения к БД: {ex.Message}";
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Войти как гость".
        /// Открывает главное окно с ролью "Гость" (без возможности фильтрации и просмотра заказов).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            var guestUser = new User
            {
                FullName = "Гость",
                Role = new Role { RoleName = "Гость" }
            };

            var mainWindow = new MainWindow(guestUser);
            mainWindow.Show();
            this.Close();
        }
    }
}