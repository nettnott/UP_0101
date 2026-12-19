using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP_0101.pages
{
    /// <summary>
    /// Форма добавления / редактирования заказа.
    /// Открыть её может только администратор.
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private readonly Orders _order;

        private readonly ObservableCollection<OrderPosition> _positions =
            new ObservableCollection<OrderPosition>();

        /// <summary>
        /// orderId == null — добавление нового заказа,
        /// иначе — редактирование существующего.
        /// </summary>
        public OrderEditPage(int? orderId)
        {
            if (!Core.IsAdmin)
            {
                MessageBox.Show("Добавлять, редактировать и удалять заказы может только администратор.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                ((MainWindow)Application.Current.MainWindow).ShowOrders();
                return;
            }

            InitializeComponent();

            StatusCombo.ItemsSource = Core.Context.Statuses.ToList();
            PickupCombo.ItemsSource = Core.Context.PickUpPoints.ToList();
            ProductCombo.ItemsSource = Core.Context.Products.OrderBy(p => p.Article).ToList();
            PositionsGrid.ItemsSource = _positions;

            if (orderId == null)
            {
                TitleText.Text = "Новый заказ";
                DeleteButton.Visibility = Visibility.Collapsed;
                OrderDatePicker.SelectedDate = DateTime.Today;
                IssueDatePicker.SelectedDate = DateTime.Today.AddDays(3);
                return;
            }

            _order = Core.Context.Orders.Find(orderId.Value);
            TitleText.Text = "Редактирование заказа";
            StatusCombo.SelectedValue = _order.StatusId;
            PickupCombo.SelectedValue = _order.PickUpPointId;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            IssueDatePicker.SelectedDate = _order.DeliveryDate;

            foreach (var po in Core.Context.ProductsOrders
                         .Where(x => x.OrderId == _order.Id).ToList())
            {
                _positions.Add(new OrderPosition
                {
                    Product = Core.Context.Products.Find(po.ProductId),
                    Quantity = po.Quantity.ToString()
                });
            }
        }

        private void AddPosition_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductCombo.SelectedItem is Products product))
            {
                MessageBox.Show("Сначала выберите товар из списка.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_positions.Any(p => p.Product?.Id == product.Id))
            {
                MessageBox.Show($"Товар «{product.Article}» уже есть в заказе.\n" +
                    "Просто измените его количество в таблице.", "Такой товар уже добавлен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _positions.Add(new OrderPosition { Product = product, Quantity = "1" });
        }

        private void RemovePosition_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is OrderPosition position)
                _positions.Remove(position);
        }

        private bool Validate()
        {
            if (StatusCombo.SelectedValue == null || PickupCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа и пункт выдачи.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (OrderDatePicker.SelectedDate == null || IssueDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа и дату выдачи.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (IssueDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (_positions.Count == 0)
            {
                MessageBox.Show("Добавьте в заказ хотя бы один товар.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            foreach (var position in _positions)
            {
                if (!int.TryParse(position.Quantity, out int qty) || qty <= 0)
                {
                    MessageBox.Show($"В позиции «{position.Article}» количество должно быть целым числом больше 0.",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            try
            {
                bool isNew = _order == null;
                Orders order = isNew ? new Orders() : _order;

                order.StatusId = (int)StatusCombo.SelectedValue;
                order.PickUpPointId = (int)PickupCombo.SelectedValue;
                order.OrderDate = OrderDatePicker.SelectedDate.Value;
                order.DeliveryDate = IssueDatePicker.SelectedDate.Value;

                if (isNew)
                {
                    order.UserId = Core.CurrentUser?.Id ?? 1;
                    order.PickUpCode = Core.Context.Orders.Any()
                        ? Core.Context.Orders.Max(o => o.PickUpCode) + 1
                        : 1000;
                    Core.Context.Orders.Add(order);
                }

                Core.Context.SaveChanges();

                foreach (var old in Core.Context.ProductsOrders
                             .Where(x => x.OrderId == order.Id).ToList())
                    Core.Context.ProductsOrders.Remove(old);

                Core.Context.SaveChanges();

                foreach (var position in _positions)
                {
                    Core.Context.ProductsOrders.Add(new ProductsOrders
                    {
                        OrderId = order.Id,
                        ProductId = position.Product.Id,
                        Quantity = int.Parse(position.Quantity)
                    });
                }

                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Заказ сохранён.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);

            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить заказ вместе с позициями? Это действие необратимо.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning)
                != MessageBoxResult.Yes)
                return;

            try
            {
                foreach (var po in Core.Context.ProductsOrders
                             .Where(x => x.OrderId == _order.Id).ToList())
                    Core.Context.ProductsOrders.Remove(po);

                Core.Context.Orders.Remove(_order);
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowOrders();
    }
}