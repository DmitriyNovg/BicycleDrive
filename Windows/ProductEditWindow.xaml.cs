using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using BicycleDrive;

namespace BicycleDrive.Windows
{
    /// <summary>
    /// Диалоговое окно добавления или редактирования товара.
    /// Выполняет валидацию полей, проверку уникальности артикула,
    /// ограничение размера фото 300×200 и удаление старого фото при замене.
    /// Одновременно может быть открыто только одно такое окно.
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        /// <summary>ID редактируемого товара (0 — добавление нового).</summary>
        private readonly int _editingId;

        /// <summary>Путь к старому фото (для удаления при замене).</summary>
        private string _oldImagePath;

        /// <summary>Путь к новому выбранному фото (ещё не сохранён).</summary>
        private string _newImagePath;

        /// <summary>Результат работы окна: заполненный объект товара.</summary>
        public Product Result { get; private set; }

        /// <summary>
        /// Инициализирует окно.
        /// </summary>
        /// <param name="existing">Существующий товар для редактирования или null.</param>
        public ProductEditWindow(Product existing = null)
        {
            InitializeComponent();

            if (existing != null)
            {
                _editingId = existing.ProductID;
                Title = "Редактирование товара";
                TxtTitle.Text = "Редактирование товара";

                // ID только для чтения (требование М3)
                LblId.Visibility = Visibility.Visible;
                TxtId.Visibility = Visibility.Visible;
                TxtId.Text = existing.ProductID.ToString();

                TxtArticle.Text = existing.ArticleNumber;
                TxtName.Text = existing.ProductName;
                TxtUnit.Text = existing.Unit;
                TxtPrice.Text = existing.Price.ToString();
                TxtManufacturer.Text = existing.Manufacturer;
                TxtDiscount.Text = existing.DiscountPercent.ToString();
                TxtQuantity.Text = existing.QuantityInStock.ToString();
                TxtDescription.Text = existing.Description;

                _oldImagePath = existing.ImageName;
                TxtImage.Text = existing.ImageName ?? "";
                ShowImagePreview(existing.ImageName);
            }

            LoadCategories();
            LoadSuppliers();

            if (existing != null)
            {
                CmbCategory.Text = existing.Category;
                CmbSupplier.Text = existing.Supplier;
            }
        }

        /// <summary>Заполняет список категорий из БД.</summary>
        private void LoadCategories()
        {
            using (var db = new BicycleDriveEntities())
            {
                var categories = db.Products
                                   .Select(p => p.Category)
                                   .Where(c => !string.IsNullOrEmpty(c))
                                   .Distinct()
                                   .ToList();
                foreach (var c in categories) CmbCategory.Items.Add(c);
            }
        }

        /// <summary>Заполняет список поставщиков из БД (требование М3).</summary>
        private void LoadSuppliers()
        {
            using (var db = new BicycleDriveEntities())
            {
                var suppliers = db.Products
                                  .Select(p => p.Supplier)
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .Distinct()
                                  .ToList();
                foreach (var s in suppliers) CmbSupplier.Items.Add(s);
            }
        }

        /// <summary>Показывает превью фото в окне.</summary>
        private void ShowImagePreview(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
            {
                ImgPreview.Source = null;
                return;
            }
            try
            {
                ImgPreview.Source = new BitmapImage(
                    new Uri($"pack://application:,,,/Images/{imageName}", UriKind.Absolute));
            }
            catch (Exception)
            {
                ImgPreview.Source = null;
            }
        }

        /// <summary>
        /// Обработчик кнопки выбора фото. Проверяет размер 300×200 px,
        /// копирует файл в папку Images приложения и удаляет старое фото.
        /// </summary>
        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите изображение товара"
            };

            if (dlg.ShowDialog() != true) return;

            // Проверка размера 300×200 (требование М3)
            using (var bmp = new Bitmap(dlg.FileName))
            {
                if (bmp.Width != 300 || bmp.Height != 200)
                {
                    MessageBox.Show(
                        $"Размер изображения должен быть ровно 300×200 пикселей.\n" +
                        $"Текущий размер: {bmp.Width}×{bmp.Height} px.\n" +
                        "Пожалуйста, измените размер изображения перед загрузкой.",
                        "Неверный размер фото",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // Копируем файл в папку Images приложения
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

            string fileName = Path.GetFileName(dlg.FileName);
            string destPath = Path.Combine(imagesFolder, fileName);

            // Удаляем старое фото, если оно есть и отличается от нового (требование М3)
            if (!string.IsNullOrEmpty(_oldImagePath))
            {
                string oldFullPath = Path.Combine(imagesFolder, _oldImagePath);
                if (File.Exists(oldFullPath) && oldFullPath != destPath)
                {
                    try { File.Delete(oldFullPath); }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось удалить старое фото: {ex.Message}",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }

            try
            {
                File.Copy(dlg.FileName, destPath, overwrite: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось скопировать файл: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _newImagePath = fileName;
            TxtImage.Text = fileName;
            ShowImagePreview(fileName);
        }

        /// <summary>Проверяет корректность ввода.</summary>
        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(TxtArticle.Text))
            {
                MessageBox.Show("Укажите артикул товара.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Укажите наименование товара.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(TxtPrice.Text.Replace(",", "."), out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(TxtDiscount.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(TxtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Количество на складе не может быть отрицательным.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Проверка уникальности артикула
            using (var db = new BicycleDriveEntities())
            {
                bool duplicate = db.Products.Any(p =>
                    p.ArticleNumber == TxtArticle.Text.Trim() && p.ProductID != _editingId);
                if (duplicate)
                {
                    MessageBox.Show("Товар с таким артикулом уже существует.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            Result = new Product
            {
                ProductID = _editingId,
                ArticleNumber = TxtArticle.Text.Trim(),
                ProductName = TxtName.Text.Trim(),
                Unit = string.IsNullOrWhiteSpace(TxtUnit.Text) ? "шт." : TxtUnit.Text.Trim(),
                Price = price,
                Supplier = CmbSupplier.Text.Trim(),
                Manufacturer = TxtManufacturer.Text.Trim(),
                Category = CmbCategory.Text.Trim(),
                DiscountPercent = discount,
                QuantityInStock = quantity,
                ImageName = string.IsNullOrWhiteSpace(TxtImage.Text) ? null : TxtImage.Text.Trim(),
                Description = TxtDescription.Text.Trim()
            };

            return true;
        }

        /// <summary>Обработчик кнопки «Сохранить».</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                DialogResult = true;
                Close();
            }
        }

        /// <summary>Обработчик кнопки «Отмена».</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}