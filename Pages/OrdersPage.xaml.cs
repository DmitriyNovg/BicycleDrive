using System;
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
    /// Страница просмотра списка заказов.
    /// Менеджер — только просмотр. Администратор — полный CRUD.
    /// Переход к редактированию по двойному клику на строку.
    /// </summary>
    public partial class OrdersPage : Page
    {
        /// <summary>Роль текущего пользователя.</summary>
        private readonly string _userRole;

        /// <summary>
        /// Строка таблицы заказов (представление для DataGrid).
        /// </summary>
        public class OrderRow
        {
            /// <summary>Номер заказа.</summary>
            public int OrderID { get; set; }
            /// <summary>Дата оформления.</summary>
            public DateTime OrderDate { get; set; }
            /// <summary>Плановая дата выдачи.</summary>
            public DateTime? DeliveryDate { get; set; }
            /// <summary>ФИО клиента.</summary>
            public string ClientFullName { get; set; }
            /// <summary>Адрес пункта выдачи.</summary>
            public string PickupAddress { get; set; }
            /// <summary>Код получения.</summary>
            public string PickupCode { get; set; }
            /// <summary>Состав заказа текстом.</summary>
            public string ItemsSummary { get; set; }
            /// <summary>Итоговая сумма.</summary>
            public decimal TotalAmount { get; set; }
            /// <summary>Статус заказа.</summary>
            public string Status { get; set; }
        }

        /// <summary>
        /// Инициализирует страницу заказов.
        /// </summary>
        /// <param name="userRole">Роль текущего пользователя.</param>
        public OrdersPage(string userRole)
        {
            InitializeComponent();
            _userRole = userRole;

            // Кнопки CRUD только у Администратора (требование М4)
            AdminButtonsPanel.Visibility = (userRole == "Администратор")
                ? Visibility.Visible : Visibility.Collapsed;

            LoadOrders();
        }

        /// <summary>Загружает заказы из БД с пунктами выдачи и позициями.</summary>
        private void LoadOrders()
        {
            using (var db = new BicycleDriveEntities())
            {
                var orders = db.Orders
                               .Include(o => o.PickupPoint)
                               .Include(o => o.OrderItems.Select(oi => oi.Product))
                               .OrderByDescending(o => o.OrderDate)
                               .ToList();

                var rows = orders.Select(o => new OrderRow
                {
                    OrderID = o.OrderID,
                    OrderDate = o.OrderDate,
                    DeliveryDate = o.DeliveryDate,
                    ClientFullName = o.ClientFullName,
                    PickupAddress = o.PickupPoint != null ? o.PickupPoint.Address : "—",
                    PickupCode = o.PickupCode,
                    Status = o.Status,
                    ItemsSummary = string.Join(", ",
                        o.OrderItems.Select(oi =>
                            $"{oi.Product?.ArticleNumber ?? "?"} x{oi.Quantity}")),
                    TotalAmount = o.OrderItems.Sum(oi => (oi.Product?.Price ?? 0m) * oi.Quantity)
                }).ToList();

                DgOrders.ItemsSource = rows;
            }
        }

        /// <summary>Двойной клик по строке — редактирование (только Админ).</summary>
        private void DgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_userRole != "Администратор") return;
            EditSelectedOrder();
        }

        /// <summary>Открывает окно добавления нового заказа.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_userRole != "Администратор")
            {
                MessageBox.Show("Добавлять заказы может только Администратор.",
                                "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка: нельзя открыть больше одного окна (требование М3 по аналогии)
            if (Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования заказа уже открыто.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var win = new OrderEditWindow { Owner = Window.GetWindow(this) };
            if (win.ShowDialog() == true && win.Result != null)
            {
                SaveOrder(win.Result, win.Items);
                LoadOrders();
                MessageBox.Show("Заказ добавлен.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>Открывает окно редактирования выбранного заказа.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e) => EditSelectedOrder();

        /// <summary>Редактирование выбранного заказа.</summary>
        private void EditSelectedOrder()
        {
            if (_userRole != "Администратор")
            {
                MessageBox.Show("Редактировать заказы может только Администратор.",
                                "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRow = DgOrders.SelectedItem as OrderRow;
            if (selectedRow == null)
            {
                MessageBox.Show("Выберите заказ для редактирования.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования заказа уже открыто.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new BicycleDriveEntities())
            {
                var order = db.Orders
                              .Include(o => o.PickupPoint)
                              .Include(o => o.OrderItems.Select(oi => oi.Product))
                              .FirstOrDefault(o => o.OrderID == selectedRow.OrderID);
                if (order == null) return;

                var win = new OrderEditWindow(order) { Owner = Window.GetWindow(this) };
                if (win.ShowDialog() == true && win.Result != null)
                {
                    SaveOrder(win.Result, win.Items, order);
                    LoadOrders();
                    MessageBox.Show("Заказ обновлён.", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        /// <summary>Сохраняет заказ (добавление или обновление).</summary>
        private void SaveOrder(Order orderData, List<(string Article, int Quantity)> items, Order existing = null)
        {
            using (var db = new BicycleDriveEntities())
            {
                Order order;
                if (existing != null)
                {
                    order = existing;
                    order.OrderDate = orderData.OrderDate;
                    order.DeliveryDate = orderData.DeliveryDate;
                    order.PickupPointID = orderData.PickupPointID;
                    order.PickupCode = orderData.PickupCode;
                    order.Status = orderData.Status;
                    order.ClientFullName = orderData.ClientFullName;

                    // Пересоздаём позиции
                    db.OrderItems.RemoveRange(order.OrderItems);
                }
                else
                {
                    order = orderData;
                    db.Orders.Add(order);
                }

                // Добавляем позиции
                foreach (var (article, qty) in items)
                {
                    var product = db.Products.First(p => p.ArticleNumber == article);
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductID = product.ProductID,
                        Quantity = qty
                    });
                }

                db.SaveChanges();
            }
        }

        /// <summary>Удаляет выбранный заказ.</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_userRole != "Администратор")
            {
                MessageBox.Show("Удалять заказы может только Администратор.",
                                "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRow = DgOrders.SelectedItem as OrderRow;
            if (selectedRow == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить заказ №{selectedRow.OrderID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new BicycleDriveEntities())
                {
                    var order = db.Orders.Find(selectedRow.OrderID);
                    if (order != null)
                    {
                        db.Orders.Remove(order);
                        db.SaveChanges();
                    }
                }
                LoadOrders();
                MessageBox.Show("Заказ удалён.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}