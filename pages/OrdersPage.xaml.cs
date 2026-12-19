using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP_0101.pages
{
    /// <summary>
    /// Список заказов: смотрят менеджер и админ, изменяет только админ.
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            AddOrderButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersList.ItemsSource = Core.Context.Orders.ToList();
        }

        private void OrdersList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Core.IsAdmin)
            {
                return;
            }
            if (OrdersList.SelectedItem is Orders o)
            {
                ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(o.Id);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowOrderEdit(null);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowProducts();
        }
    }
}