using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP_0101.pages
{
    /// <summary>
    /// Форма добавления/редактирования заказа (только администратор).
    /// Поддерживает несколько позиций товаров через связующую таблицу OrderProducts (п.4.5, 4.8).
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private readonly Orders _order;

        /// <summary>
        /// Список товаров для выпадающего списка в DataGrid.
        /// </summary>
        public ObservableCollection<Products> AllProducts { get; }

        /// <summary>
        /// Текущие позиции заказа (строки таблицы на форме).
        /// </summary>
        public ObservableCollection<OrderPosition> Positions { get; } = new ObservableCollection<OrderPosition>();

        public OrderEditPage(int? orderId)
        {
            InitializeComponent();

            AllProducts = new ObservableCollection<Products>(Core.Context.Products.OrderBy(p => p.ItemNumber).ToList());
            StatusCombo.ItemsSource = Core.Context.OrderStatuses.ToList();
            PickupCombo.ItemsSource = Core.Context.PickUpPoints.ToList();
            PositionsGrid.ItemsSource = Positions;

            if (orderId == null)
            {
                DeleteButton.Visibility = Visibility.Collapsed;
                OrderDatePicker.SelectedDate = DateTime.Today;
                Positions.Add(new OrderPosition());
                DataContext = this;
                return;
            }

            _order = Core.Context.Orders.Find(orderId.Value);
            if (_order == null)
            {
                MessageBox.Show(
                    "Заказ не найден в базе данных.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                ((MainWindow)Application.Current.MainWindow).ShowOrders();
                return;
            }

            IdText.Text = $"ID заказа: {_order.ID} (только для чтения)";
            IdText.Visibility = Visibility.Visible;

            StatusCombo.SelectedValue = _order.StatusID;
            PickupCombo.SelectedValue = _order.PickUpPointID;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            IssueDatePicker.SelectedDate = _order.DeliveryDate;

            foreach (var po in _order.OrderProducts)
            {
                Positions.Add(new OrderPosition
                {
                    ProductID = po.ProductID,
                    Quantity = po.Quantity.ToString()
                });
            }

            DataContext = this;
        }

        /// <summary>
        /// Добавляет пустую строку позиции в таблицу.
        /// </summary>
        private void AddPosition_Click(object sender, RoutedEventArgs e)
            => Positions.Add(new OrderPosition());

        /// <summary>
        /// Удаляет выбранную строку позиции.
        /// </summary>
        private void RemovePosition_Click(object sender, RoutedEventArgs e)
        {
            if (PositionsGrid.SelectedItem is OrderPosition pos)
                Positions.Remove(pos);
            else
                MessageBox.Show(
                    "Выберите позицию для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                    );
        }

        /// <summary>
        /// Проверка ввода и сохранение заказа со всеми позициями.
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();

            if (StatusCombo.SelectedValue == null)
                errors.AppendLine("• не выбран статус заказа");
            if (PickupCombo.SelectedValue == null)
                errors.AppendLine("• не выбран адрес пункта выдачи");
            if (OrderDatePicker.SelectedDate == null)
                errors.AppendLine("• не указана дата заказа");
            if (IssueDatePicker.SelectedDate == null)
                errors.AppendLine("• не указана дата выдачи");
            if (OrderDatePicker.SelectedDate != null && IssueDatePicker.SelectedDate != null && IssueDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
                errors.AppendLine("• дата выдачи не может быть раньше даты заказа");

            if (Positions.Count == 0)
            {
                errors.AppendLine("• в заказе должна быть хотя бы одна позиция товара");
            }
            else
            {
                var seenProducts = new System.Collections.Generic.HashSet<int>();
                for (int i = 0; i < Positions.Count; i++)
                {
                    var pos = Positions[i];
                    if (pos.ProductID == null)
                    {
                        errors.AppendLine($"• позиция {i + 1}: не выбран товар (артикул)");
                        continue;
                    }

                    if (!int.TryParse((pos.Quantity ?? "").Trim(), out int qty) || qty < 1)
                        errors.AppendLine($"• позиция {i + 1}: количество должно быть целым числом от 1");

                    if (!seenProducts.Add(pos.ProductID.Value))
                        errors.AppendLine($"• позиция {i + 1}: товар уже добавлен в заказ — объедините количество");
                }
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(
                    "Исправьте ошибки в форме:\n" + errors,
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                return;
            }

            try
            {
                var order = _order ?? new Orders { Users = Core.CurrentUser };
                order.StatusID = (int)StatusCombo.SelectedValue;
                order.PickUpPointID = (int)PickupCombo.SelectedValue;
                order.OrderDate = OrderDatePicker.SelectedDate.Value;
                order.DeliveryDate = IssueDatePicker.SelectedDate.Value;

                if (_order == null)
                {
                    Core.Context.Orders.Add(order);
                    Core.Context.SaveChanges();
                }
                else
                {
                    Core.Context.OrderProducts.RemoveRange(_order.OrderProducts.ToList());
                    Core.Context.SaveChanges();
                }

                foreach (var pos in Positions)
                {
                    Core.Context.OrderProducts.Add(new OrderProducts
                    {
                        OrderID = order.ID,
                        ProductID = pos.ProductID.Value,
                        Quantity = int.Parse(pos.Quantity.Trim())
                    });
                }

                Core.Context.SaveChanges();

                MessageBox.Show(
                    "Заказ сохранён в базе данных.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                    );
                ((MainWindow)Application.Current.MainWindow).ShowOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }

        /// <summary>
        /// Удаление заказа вместе со всеми его позициями.
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Удалить заказ безвозвратно?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                var order = Core.Context.Orders.Find(_order.ID);
                Core.Context.OrderProducts.RemoveRange(order.OrderProducts.ToList());
                Core.Context.Orders.Remove(order);
                Core.Context.SaveChanges();

                MessageBox.Show(
                    "Заказ удалён.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                    );
                ((MainWindow)Application.Current.MainWindow).ShowOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка удаления заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }

        /// <summary>
        /// Возврат к списку заказов без сохранения.
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }
    }
}