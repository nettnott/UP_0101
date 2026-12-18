using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP_0101.pages
{
    /// <summary>
    /// Список заказов: просмотр для менеджера/администратора,
    /// добавление/редактирование — только администратор.
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            try
            {
                OrdersList.ItemsSource = Core.Context.Orders
                    .OrderByDescending(o => o.OrderDate).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            AddOrderButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OrdersList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Core.IsAdmin) return;
            if (OrdersList.SelectedItem is Orders o)
                ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(o.Id);
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(null);

        private void BackButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowProducts();
    }
}