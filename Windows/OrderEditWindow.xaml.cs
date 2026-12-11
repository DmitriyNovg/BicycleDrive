using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BicycleDrive;

namespace BicycleDrive.Windows
{
    /// <summary>
    /// Диалоговое окно добавления или редактирования заказа.
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        /// <summary>ID редактируемого заказа (0 — новый).</summary>
        private readonly int _editingId;

        /// <summary>Результат работы окна.</summary>
        public Order Result { get; private set; }

        /// <summary>Список позиций заказа (артикул, количество).</summary>
        public List<(string Article, int Quantity)> Items { get; private set; }

        /// <summary>
        /// Инициализирует окно.
        /// </summary>
        /// <param name="existing">Существующий заказ или null.</param>
        public OrderEditWindow(Order existing = null)
        {
            InitializeComponent();
            LoadPickupPoints();

            if (existing != null)
            {
                _editingId = existing.OrderID;
                Title = "Редактирование заказа";
                TxtTitle.Text = "Редактирование заказа";

                LblId.Visibility = Visibility.Visible;
                TxtId.Visibility = Visibility.Visible;
                TxtId.Text = existing.OrderID.ToString();

                DpOrderDate.SelectedDate = existing.OrderDate;
                DpDeliveryDate.SelectedDate = existing.DeliveryDate;
                CmbPickupAddress.Text = existing.PickupPoint?.Address ?? "";
                TxtPickupCode.Text = existing.PickupCode;
                CmbStatus.Text = existing.Status;
                TxtClientFullName.Text = existing.ClientFullName;

                // Формируем строку состава заказа
                var itemsText = string.Join(Environment.NewLine,
                    existing.OrderItems.Select(oi =>
                        $"{oi.Product?.ArticleNumber ?? "?"}, {oi.Quantity}"));
                TxtOrderItems.Text = itemsText;
            }
            else
            {
                DpOrderDate.SelectedDate = DateTime.Today;
            }
        }

        /// <summary>Заполняет ComboBox адресами пунктов выдачи.</summary>
        private void LoadPickupPoints()
        {
            using (var db = new BicycleDriveEntities())
            {
                var addresses = db.PickupPoints
                                  .Select(p => p.Address)
                                  .OrderBy(a => a)
                                  .ToList();
                foreach (var a in addresses) CmbPickupAddress.Items.Add(a);
            }
        }

        /// <summary>Проверяет корректность ввода.</summary>
        private bool Validate()
        {
            if (DpOrderDate.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (DpDeliveryDate.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату выдачи.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(CmbPickupAddress.Text))
            {
                MessageBox.Show("Выберите адрес пункта выдачи.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(CmbStatus.Text))
            {
                MessageBox.Show("Выберите статус заказа.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Парсинг состава заказа
            Items = new List<(string, int)>();
            string[] lines = TxtOrderItems.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length != 2 ||
                    !int.TryParse(parts[1].Trim(), out int qty) || qty <= 0)
                {
                    MessageBox.Show(
                        $"Неверный формат строки состава заказа: \"{line}\".\n" +
                        "Ожидаемый формат: АРТИКУЛ, КОЛИЧЕСТВО\n" +
                        "Пример: А112Т4, 2",
                        "Ошибка ввода",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Проверка существования артикула
                using (var db = new BicycleDriveEntities())
                {
                    if (!db.Products.Any(p => p.ArticleNumber == parts[0].Trim()))
                    {
                        MessageBox.Show($"Товар с артикулом \"{parts[0].Trim()}\" не найден в базе.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }

                Items.Add((parts[0].Trim(), qty));
            }

            if (Items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию в состав заказа.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        /// <summary>Обработчик кнопки «Сохранить».</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            using (var db = new BicycleDriveEntities())
            {
                // Находим пункт выдачи по адресу
                var pickupPoint = db.PickupPoints
                                    .FirstOrDefault(p => p.Address == CmbPickupAddress.Text.Trim());
                if (pickupPoint == null)
                {
                    MessageBox.Show("Выбранный пункт выдачи не найден.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Result = new Order
                {
                    OrderID = _editingId,
                    OrderDate = DpOrderDate.SelectedDate.Value,
                    DeliveryDate = DpDeliveryDate.SelectedDate.Value,
                    PickupPointID = pickupPoint.PickupPointID,
                    PickupCode = TxtPickupCode.Text.Trim(),
                    Status = CmbStatus.Text.Trim(),
                    ClientFullName = TxtClientFullName.Text.Trim()
                };
            }

            DialogResult = true;
            Close();
        }

        /// <summary>Обработчик кнопки «Отмена».</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}