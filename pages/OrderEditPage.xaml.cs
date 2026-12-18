using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP_0101.pages
{
    /// <summary>
    /// Форма добавления/редактирования заказа (только администратор).
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private readonly Orders _order;
        // Позиции редактируются в памяти, в БД пишутся при сохранении
        private readonly ObservableCollection<OrderPosition> _positions = new ObservableCollection<OrderPosition>();

        public OrderEditPage(int? orderId)
        {
            InitializeComponent();
            StatusCombo.ItemsSource = Core.Context.Statuses.ToList();
            PointCombo.ItemsSource = Core.Context.PickUpPoints.ToList();
            ProductCombo.ItemsSource = Core.Context.Products.ToList();
            ProductCombo.DisplayMemberPath = "Article";
            PositionsList.ItemsSource = _positions;

            if (orderId == null)
            {
                DeleteButton.Visibility = Visibility.Collapsed;
                OrderDatePick.SelectedDate = DateTime.Today;
                DeliveryDatePick.SelectedDate = DateTime.Today.AddDays(3);
                return;
            }

            _order = Core.Context.Orders.Find(orderId.Value);
            TitleText.Text = "Редактирование заказа";
            StatusCombo.SelectedValue = _order.StatusId;
            PointCombo.SelectedValue = _order.PickUpPointId;
            OrderDatePick.SelectedDate = _order.OrderDate;
            DeliveryDatePick.SelectedDate = _order.DeliveryDate;

            foreach (var po in Core.Context.ProductsOrders.Where(x => x.OrderId == _order.Id))
                _positions.Add(new OrderPosition { ProductID = po.ProductId, Quantity = po.Quantity.ToString() });
        }

        private void AddPosition_Click(object sender, RoutedEventArgs e)
        {
            if (ProductCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар для добавления в заказ.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _positions.Add(new OrderPosition
            {
                ProductID = (int)ProductCombo.SelectedValue,
                Quantity = "1"
            });
        }

        private void RemovePosition_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is OrderPosition pos)
                _positions.Remove(pos);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (StatusCombo.SelectedValue == null || PointCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус и пункт выдачи.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (OrderDatePick.SelectedDate == null || DeliveryDatePick.SelectedDate == null
                || DeliveryDatePick.SelectedDate < OrderDatePick.SelectedDate)
            {
                MessageBox.Show("Укажите корректные даты: дата доставки не раньше даты заказа.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (_positions.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию товара.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            foreach (var pos in _positions)
            {
                if (!int.TryParse(pos.Quantity, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Количество в позициях — целое число больше 0.", "Ошибка ввода",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                var order = _order ?? new Orders
                {
                    UserId = Core.CurrentUser?.Id ?? 1,
                    // Код выдачи = максимальный + 1
                    PickUpCode = Core.Context.Orders.Any() ? Core.Context.Orders.Max(o => o.PickUpCode) + 1 : 1000
                };
                order.StatusId = (int)StatusCombo.SelectedValue;
                order.PickUpPointId = (int)PointCombo.SelectedValue;
                order.OrderDate = OrderDatePick.SelectedDate.Value;
                order.DeliveryDate = DeliveryDatePick.SelectedDate.Value;

                if (_order == null) Core.Context.Orders.Add(order);
                Core.Context.SaveChanges();

                // Перезаписываем позиции заказа
                foreach (var old in Core.Context.ProductsOrders.Where(x => x.OrderId == order.Id).ToList())
                    Core.Context.ProductsOrders.Remove(old);
                foreach (var pos in _positions)
                    Core.Context.ProductsOrders.Add(new ProductsOrders
                    {
                        OrderId = order.Id,
                        ProductId = pos.ProductID.Value,
                        Quantity = int.Parse(pos.Quantity)
                    });
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Заказ сохранён.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить заказ безвозвратно?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            try
            {
                foreach (var po in Core.Context.ProductsOrders.Where(x => x.OrderId == _order.Id).ToList())
                    Core.Context.ProductsOrders.Remove(po);
                Core.Context.Orders.Remove(_order);
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowOrders();
    }
}