using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP_0101.pages
{
    /// <summary>
    /// Страница "Заказы".
    /// Менеджер и администратор — просмотр;
    /// администратор — ещё добавление, редактирование и удаление.
    /// </summary>
    public partial class OrdersPage : Page
    {
        /// <summary>
        /// Строка таблицы заказов (готовые для показа текстовые поля).
        /// </summary>
        private class OrderRow
        {
            /// <summary>Номер заказа.</summary>
            public int Id { get; set; }

            /// <summary>Список артикулов с количеством через запятую.</summary>
            public string Articles { get; set; }

            /// <summary>Название статуса.</summary>
            public string Status { get; set; }

            /// <summary>Адрес пункта выдачи.</summary>
            public string PickupAddress { get; set; }

            /// <summary>Дата заказа.</summary>
            public string OrderDate { get; set; }

            /// <summary>Дата выдачи.</summary>
            public string DeliveryDate { get; set; }
        }

        public OrdersPage()
        {
            InitializeComponent();
            LoadOrders();

            // Кнопка добавления заказа видна только администратору
            AddOrderButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Загружает заказы из базы и заполняет таблицу.</summary>
        private void LoadOrders()
        {
            try
            {
                // Сначала выгружаем заказы из БД, потом формируем строки
                var orders = Core.Context.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                OrdersList.ItemsSource = orders.Select(o => new OrderRow
                {
                    Id = o.Id,
                    Articles = string.Join(", ",
                        o.ProductsOrders.Select(p => $"{p.Products.Article} × {p.Quantity}")),
                    Status = o.Statuses?.Name ?? "—",
                    PickupAddress = o.PickUpPoints?.Address ?? "—",
                    OrderDate = o.OrderDate.ToString("dd.MM.yyyy"),
                    DeliveryDate = o.DeliveryDate.ToString("dd.MM.yyyy")
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Клик по строке — открыть редактирование (только администратор).</summary>
        private void OrdersList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Core.IsAdmin) return;

            if (OrdersList.SelectedItem is OrderRow row)
                ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(row.Id);
        }

        /// <summary>Кнопка "Добавить заказ".</summary>
        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(null);

        /// <summary>Кнопка "Назад" — к списку товаров.</summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowProducts();
    }
}