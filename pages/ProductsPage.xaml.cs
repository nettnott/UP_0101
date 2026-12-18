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
                // Если БД недоступна — сообщаем и показываем пустой список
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

        /// <summary>
        /// Заполняет SupplierFilterCombo поставщиками из БД.
        /// Первый элемент "Все поставщики" (Tag = null) — сброс фильтра.
        /// </summary>
        private void LoadSuppliers()
        {
            var suppliers = Core.Context.Suppliers.OrderBy(s => s.Name).ToList();
            SupplierFilterCombo.Items.Clear();
            SupplierFilterCombo.Items.Add(new ComboBoxItem { Content = "Все поставщики", Tag = null });
            foreach (var s in suppliers)
                SupplierFilterCombo.Items.Add(new ComboBoxItem { Content = s.Name, Tag = s.Id });
            SupplierFilterCombo.SelectedIndex = 0;
        }

        /// <summary>
        /// Фильтр + поиск + сортировка применяются совместно.
        /// </summary>
        private void ApplyView()
        {
            IEnumerable<Products> view = _all;

            // Фильтр по поставщику
            if (SupplierFilterCombo.SelectedItem is ComboBoxItem sel && sel.Tag != null)
            {
                int supplierId = (int)sel.Tag;
                view = view.Where(p => p.SupplierId == supplierId);
            }

            // Поиск по всем текстовым полям
            string q = SearchBox.Text.Trim().ToLower();
            if (q.Length > 0)
            {
                view = view.Where(p =>
                    (p.Article != null && p.Article.ToLower().Contains(q)) ||
                    (p.Name != null && p.Name.ToLower().Contains(q)) ||
                    (p.Description != null && p.Description.ToLower().Contains(q)) ||
                    (p.ProductCategories?.Name?.ToLower().Contains(q) ?? false) ||
                    (p.Producers?.Name?.ToLower().Contains(q) ?? false) ||
                    (p.Suppliers?.Name?.ToLower().Contains(q) ?? false) ||
                    (p.ProductTypes?.Name?.ToLower().Contains(q) ?? false) ||
                    (p.SizeRanges?.Range?.ToLower().Contains(q) ?? false));
            }

            // Сортировка (направление сохраняется при поиске и фильтрации)
            switch (SortCombo.SelectedIndex)
            {
                case 1: view = _ascending ? view.OrderBy(p => p.QuantityOnStock) : view.OrderByDescending(p => p.QuantityOnStock); break;
                case 2: view = _ascending ? view.OrderBy(p => p.Price) : view.OrderByDescending(p => p.Price); break;
                case 3: view = _ascending ? view.OrderBy(p => p.Discount) : view.OrderByDescending(p => p.Discount); break;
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

        /// <summary>
        /// Клик по строке — редактирование, доступно только администратору.
        /// </summary>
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