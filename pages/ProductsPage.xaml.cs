using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP_0101.pages
{
    /// <summary>
    /// Список товаров: поиск, сортировка и фильтр применяются одновременно и в реальном времени.
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Products> _all;
        private bool _ascending = true;

        public ProductsPage()
        {
            InitializeComponent();
            try
            {
                _all = Core.Context.Products.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары из базы данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _all = new List<Products>();
            }

            LoadSuppliers();
            ToolsPanel.Visibility = Core.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            AddProductButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = Core.CanOrders ? Visibility.Visible : Visibility.Collapsed;
            ApplyView();
        }

        private void LoadSuppliers()
        {
            var suppliers = Core.Context.Suppliers.OrderBy(s => s.Name).ToList();

            SupplierFilterCombo.Items.Clear();
            SupplierFilterCombo.Items.Add(new ComboBoxItem { Content = "Все поставщики", Tag = null });

            foreach (var supplier in suppliers)
                SupplierFilterCombo.Items.Add(new ComboBoxItem { Content = supplier.Name, Tag = supplier.Id });

            SupplierFilterCombo.SelectedIndex = 0;
        }

        private void ApplyView()
        {
            IEnumerable<Products> view = _all;

            if (SupplierFilterCombo.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                int supplierId = (int)item.Tag;
                view = view.Where(p => p.SupplierId == supplierId);
            }

            string q = SearchBox.Text.Trim().ToLower();
            if (q.Length > 0)
            {
                view = view.Where(p =>
                    (p.Article ?? "").ToLower().Contains(q) ||
                    (p.Name ?? "").ToLower().Contains(q) ||
                    (p.Description ?? "").ToLower().Contains(q) ||
                    (p.ProductCategories?.Name ?? "").ToLower().Contains(q) ||
                    (p.Producers?.Name ?? "").ToLower().Contains(q) ||
                    (p.Suppliers?.Name ?? "").ToLower().Contains(q));
            }


            switch (SortCombo.SelectedIndex)
            {
                case 1:
                    view = _ascending ? view.OrderBy(p => p.QuantityOnStock) : view.OrderByDescending(p => p.QuantityOnStock); break;

                case 2: 
                    view = _ascending ? view.OrderBy(p => p.Price) : view.OrderByDescending(p => p.Price); break;
                case 3: 
                    view = _ascending ? view.OrderBy(p => p.Discount) : view.OrderByDescending(p => p.Discount); break;
            }

            ProductsList.ItemsSource = view.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyView();

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { if (IsLoaded) ApplyView(); }

        private void SupplierFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { if (IsLoaded) ApplyView(); }

        private void DirectionButton_Click(object sender, RoutedEventArgs e)
        {
            _ascending = !_ascending;
            DirectionButton.Content = _ascending ? "По возрастанию" : "По убыванию";
            ApplyView();
        }

        private void ProductsList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Core.IsAdmin) return;
            if (ProductsList.SelectedItem is Products p)
                ((MainWindow)Application.Current.MainWindow).ShowProductEdit(p.Id);
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowProductEdit(null);

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowOrders();

        private void BackButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowLogin();
    }
}