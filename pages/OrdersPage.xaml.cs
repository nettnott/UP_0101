using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity;
using WSUniversalLib;

namespace UP_0101.pages
{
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

        private void CalculatePurchase_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is Orders selectedOrder)
            {
                var calculation = new Calculation();

                var lines = new List<string> { $"Заказ № {selectedOrder.Id}. Расчёт закупки:" };
                long total = 0;
                bool hasError = false;

                var orderPositions = Core.Context.ProductsOrders
                    .Include(p => p.Products)
                    .Where(po => po.OrderId == selectedOrder.Id)
                    .ToList();

                if (!orderPositions.Any())
                {
                    MessageBox.Show("В этом заказе нет позиций.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                foreach (var position in orderPositions)
                {
                    var product = position.Products;
                    int quantity = calculation.GetQuantityForOrder(
                        product.ProductCategoryId,
                        product.SupplierId,
                        position.Quantity,
                        (float)product.Price,
                        product.Discount
                    );

                    if (quantity < 0)
                    {
                        lines.Add($"{product.Article} — расчёт недоступен (ошибка в данных товара).");
                        hasError = true;
                    }
                    else
                    {
                        lines.Add($"{product.Article} (кол-во: {position.Quantity}) → Закупить: {quantity:N0} усл. ед.");
                        total += quantity;
                    }
                }

                lines.Add("----------------------------------------");
                lines.Add(hasError ? "ИТОГО: не рассчитано из-за ошибок." : $"ИТОГО к закупке: {total:N0} усл. ед.");

                PurchaseResultText.Text = string.Join(Environment.NewLine, lines);
                PurchaseResultText.Visibility = Visibility.Visible;
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите заказ из списка для расчёта.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}