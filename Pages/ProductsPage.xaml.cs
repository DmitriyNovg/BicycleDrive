using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity;
using BicycleDrive;
using BicycleDrive.Windows;

namespace BicycleDrive.Pages
{
    /// <summary>
    /// Страница каталога товаров.
    /// Поддерживает поиск по всем текстовым полям, сортировку по цене/количеству/скидке,
    /// фильтрацию по диапазонам скидки и переход к редактированию по двойному клику.
    /// </summary>
    public partial class ProductsPage : Page
    {
        /// <summary>Роль текущего пользователя.</summary>
        private readonly string _userRole;

        /// <summary>Полный список товаров из БД.</summary>
        private List<Product> _allProducts;

        /// <summary>
        /// Инициализирует страницу товаров.
        /// </summary>
        /// <param name="userRole">Роль пользователя.</param>
        public ProductsPage(string userRole)
        {
            InitializeComponent();
            _userRole = userRole;
            LoadProducts();
            ConfigureUI();
            LoadSortOptions();
            LoadDiscountRanges();
        }

        /// <summary>Загружает товары из БД.</summary>
        private void LoadProducts()
        {
            using (var db = new BicycleDriveEntities())
            {
                _allProducts = db.Products.ToList();
            }
            LstProducts.ItemsSource = _allProducts;
        }

        /// <summary>Настраивает видимость панели фильтров.</summary>
        private void ConfigureUI()
        {
            bool showFilters = _userRole == "Менеджер" || _userRole == "Администратор";
            FiltersPanel.Visibility = showFilters ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Заполняет ComboBox сортировки.</summary>
        private void LoadSortOptions()
        {
            if (CmbSort == null) return;
            CmbSort.Items.Clear();
            CmbSort.Items.Add(new ComboBoxItem { Content = "Без сортировки" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По цене (возр.)" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По цене (убыв.)" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По количеству на складе (возр.)" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По количеству на складе (убыв.)" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По скидке (возр.)" });
            CmbSort.Items.Add(new ComboBoxItem { Content = "По скидке (убыв.)" });
            CmbSort.SelectedIndex = 0;
        }

        /// <summary>Заполняет ComboBox диапазонов скидки (требование М3).</summary>
        private void LoadDiscountRanges()
        {
            if (CmbFilterDiscount == null) return;
            CmbFilterDiscount.Items.Clear();
            CmbFilterDiscount.Items.Add(new ComboBoxItem { Content = "Все диапазоны" });
            CmbFilterDiscount.Items.Add(new ComboBoxItem { Content = "0–11,99%" });
            CmbFilterDiscount.Items.Add(new ComboBoxItem { Content = "12–18,99%" });
            CmbFilterDiscount.Items.Add(new ComboBoxItem { Content = "19% и более" });
            CmbFilterDiscount.SelectedIndex = 0;
        }

        /// <summary>
        /// Применяет поиск, фильтр по диапазону скидки и сортировку в реальном времени.
        /// </summary>
        private void ApplyFilters()
        {
            if (_allProducts == null) return;

            IEnumerable<Product> result = _allProducts;

            // 1. Поиск по всем текстовым полям одновременно (требование М3)
            string search = TxtSearch?.Text?.ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(p =>
                    (p.ProductName ?? "").ToLower().Contains(search) ||
                    (p.ArticleNumber ?? "").ToLower().Contains(search) ||
                    (p.Description ?? "").ToLower().Contains(search) ||
                    (p.Category ?? "").ToLower().Contains(search) ||
                    (p.Manufacturer ?? "").ToLower().Contains(search) ||
                    (p.Supplier ?? "").ToLower().Contains(search) ||
                    (p.Unit ?? "").ToLower().Contains(search));
            }

            // 2. Фильтр по диапазону скидки (требование М3)
            if (CmbFilterDiscount?.SelectedItem is ComboBoxItem selectedRange &&
                selectedRange.Content.ToString() != "Все диапазоны")
            {
                string range = selectedRange.Content.ToString();
                switch (range)
                {
                    case "0–11,99%":
                        result = result.Where(p => p.DiscountPercent >= 0 && p.DiscountPercent <= 11);
                        break;
                    case "12–18,99%":
                        result = result.Where(p => p.DiscountPercent >= 12 && p.DiscountPercent <= 18);
                        break;
                    case "19% и более":
                        result = result.Where(p => p.DiscountPercent >= 19);
                        break;
                }
            }

            // 3. Сортировка (требование М3: цена, количество, скидка)
            if (CmbSort?.SelectedItem is ComboBoxItem selectedSort)
            {
                switch (selectedSort.Content.ToString())
                {
                    case "По цене (возр.)":
                        result = result.OrderBy(p => p.Price); break;
                    case "По цене (убыв.)":
                        result = result.OrderByDescending(p => p.Price); break;
                    case "По количеству на складе (возр.)":
                        result = result.OrderBy(p => p.QuantityInStock); break;
                    case "По количеству на складе (убыв.)":
                        result = result.OrderByDescending(p => p.QuantityInStock); break;
                    case "По скидке (возр.)":
                        result = result.OrderBy(p => p.DiscountPercent); break;
                    case "По скидке (убыв.)":
                        result = result.OrderByDescending(p => p.DiscountPercent); break;
                }
            }

            LstProducts.ItemsSource = result.ToList();
        }

        /// <summary>Обработчик изменения текста поиска.</summary>
        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
            => ApplyFilters();

        /// <summary>Обработчик изменения сортировки.</summary>
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => ApplyFilters();

        /// <summary>Обработчик изменения фильтра по диапазону скидки.</summary>
        private void CmbFilterDiscount_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => ApplyFilters();

        /// <summary>
        /// Обработчик двойного клика по элементу списка — открывает окно редактирования
        /// (только для Администратора).
        /// </summary>
        private void LstProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_userRole != "Администратор") return;
            var product = LstProducts.SelectedItem as Product;
            if (product == null) return;

            // Проверка: нельзя открыть больше одного окна редактирования (требование М3)
            if (Application.Current.Windows.OfType<ProductEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования товара уже открыто. " +
                                "Закройте его, чтобы открыть другое.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var win = new ProductEditWindow(product) { Owner = Window.GetWindow(this) };
            if (win.ShowDialog() == true)
            {
                LoadProducts();
                ApplyFilters();
            }
        }
    }
}