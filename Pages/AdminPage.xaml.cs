using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BicycleDrive;
using BicycleDrive.Windows;

namespace BicycleDrive.Pages
{
    /// <summary>
    /// Страница администрирования для управления товарами (CRUD операции).
    /// Доступна только пользователям с ролью «Администратор».
    /// </summary>
    public partial class AdminPage : Page
    {
        /// <summary>
        /// Инициализирует страницу администрирования.
        /// </summary>
        public AdminPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        /// <summary>
        /// Загружает список товаров для отображения в таблице.
        /// </summary>
        private void LoadProducts()
        {
            using (var db = new BicycleDriveEntities())
            {
                DgAdminProducts.ItemsSource = db.Products
                                                .OrderBy(p => p.ArticleNumber)
                                                .ToList();
            }
        }

        /// <summary>
        /// Открывает окно добавления нового товара.
        /// </summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.Windows.OfType<ProductEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования товара уже открыто.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var win = new ProductEditWindow { Owner = Window.GetWindow(this) };

            if (win.ShowDialog() == true)
            {
                using (var db = new BicycleDriveEntities())
                {
                    db.Products.Add(win.Result);
                    db.SaveChanges();
                }
                LoadProducts();
                MessageBox.Show("Товар добавлен.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Открывает окно редактирования выбранного товара.
        /// </summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgAdminProducts.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Application.Current.Windows.OfType<ProductEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования товара уже открыто.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var win = new ProductEditWindow(selected) { Owner = Window.GetWindow(this) };

            if (win.ShowDialog() == true)
            {
                using (var db = new BicycleDriveEntities())
                {
                    var entity = db.Products.Find(win.Result.ProductID);
                    if (entity != null)
                    {
                        entity.ArticleNumber = win.Result.ArticleNumber;
                        entity.ProductName = win.Result.ProductName;
                        entity.Unit = win.Result.Unit;
                        entity.Price = win.Result.Price;
                        entity.Supplier = win.Result.Supplier;
                        entity.Manufacturer = win.Result.Manufacturer;
                        entity.Category = win.Result.Category;
                        entity.DiscountPercent = win.Result.DiscountPercent;
                        entity.QuantityInStock = win.Result.QuantityInStock;
                        entity.ImageName = win.Result.ImageName;
                        entity.Description = win.Result.Description;
                        db.SaveChanges();
                    }
                }
                LoadProducts();
                MessageBox.Show("Товар обновлён.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Удаляет выбранный товар после подтверждения.
        /// Товар, присутствующий в заказах, удалить нельзя (требование М3).
        /// </summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgAdminProducts.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для удаления.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка: участвует ли товар в заказах (требование М3)
            using (var db = new BicycleDriveEntities())
            {
                bool inOrder = db.OrderItems.Any(oi => oi.ProductID == selected.ProductID);
                if (inOrder)
                {
                    MessageBox.Show(
                        $"Нельзя удалить товар \"{selected.ProductName}\": " +
                        "он присутствует в одном или нескольких заказах. " +
                        "Сначала удалите или измените соответствующие заказы.",
                        "Удаление невозможно",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            var result = MessageBox.Show(
                $"Удалить товар \"{selected.ProductName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new BicycleDriveEntities())
                {
                    var entity = db.Products.Find(selected.ProductID);
                    if (entity != null)
                    {
                        // Удаляем файл фото с диска
                        if (!string.IsNullOrEmpty(entity.ImageName))
                        {
                            string imgPath = Path.Combine(
                                AppDomain.CurrentDomain.BaseDirectory, "Images", entity.ImageName);
                            if (File.Exists(imgPath))
                            {
                                try { File.Delete(imgPath); } catch { /* не критично */ }
                            }
                        }

                        db.Products.Remove(entity);
                        db.SaveChanges();
                    }
                }
                LoadProducts();
                MessageBox.Show("Товар удалён.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}