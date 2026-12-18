using System;
using System.Collections.Generic;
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
    /// Список товаров: поиск, сортировка и фильтр применяются одновременно и в реальном времени.
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Products> _all;
        private bool _ascending = true;

        public ProductsPage()
        {
            InitializeComponent();
            _all = Core.Context.Products.ToList();
            LoadManufacturers();
            ToolsPanel.Visibility = Core.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            AddProductButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = Core.CanOrders ? Visibility.Visible : Visibility.Collapsed;
            ApplyView();
        }

        /// <summary>
        /// Заполняет ComboBox ManufacturerFilterCombo списком производителей из БД.
        /// Первый элемент всегда "Все производители" с Tag = null для сброса фильтра.
        /// </summary>
        private void LoadManufacturers()
        {
            var manufacturers = Core.Context.Manufacturers.OrderBy(m => m.Name).ToList();

            ManufacturerFilterCombo.Items.Clear();

            ManufacturerFilterCombo.Items.Add(new ComboBoxItem
            {
                Content = "Все производители",
                Tag = null
            });

            foreach (var manufacturer in manufacturers)
            {
                ManufacturerFilterCombo.Items.Add(new ComboBoxItem
                {
                    Content = manufacturer.Name,
                    Tag = manufacturer.ID
                });
            }

            ManufacturerFilterCombo.SelectedIndex = 0;
        }


        /// <summary>
        /// Фильтр + поиск + сортировка.
        /// </summary>
        private void ApplyView()
        {
            IEnumerable<Products> view = _all;

            if (ManufacturerFilterCombo.SelectedItem is ComboBoxItem selectedManufacturer && selectedManufacturer.Tag != null)
            {
                int manufacturerId = (int)selectedManufacturer.Tag;
                view = view.Where(p => p.ManufacturerID == manufacturerId);
            }

            string q = SearchBox.Text.Trim().ToLower();
            if (q.Length > 0)
            {
                view = view.Where(p =>
                    (p.ItemNumber != null && p.ItemNumber.ToLower().Contains(q)) ||
                    (p.Name != null && p.Name.ToLower().Contains(q)) ||
                    (p.Description != null && p.Description.ToLower().Contains(q)) ||
                    (p.Categories != null && p.Categories.Name != null && p.Categories.Name.ToLower().Contains(q)) ||
                    (p.Manufacturers != null && p.Manufacturers.Name != null && p.Manufacturers.Name.ToLower().Contains(q)) ||
                    (p.Providers != null && p.Providers.Name != null && p.Providers.Name.ToLower().Contains(q)) ||
                    (p.UnitsOfMeasurement != null && p.UnitsOfMeasurement.Name != null && p.UnitsOfMeasurement.Name.ToLower().Contains(q)));
            }

            switch (SortCombo.SelectedIndex)
            {
                case 1: view = _ascending ? view.OrderBy(p => p.QuantityInStock) : view.OrderByDescending(p => p.QuantityInStock); break;
                case 2: view = _ascending ? view.OrderBy(p => p.Price) : view.OrderByDescending(p => p.Price); break;
                case 3: view = _ascending ? view.OrderBy(p => p.Discount) : view.OrderByDescending(p => p.Discount); break;
            }

            ProductsList.ItemsSource = view.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyView();
        }
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyView();
            }
        }
        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyView();
            }
        }

        private void ManufacturerFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyView();
            }
        }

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
            if (!Core.IsAdmin)
            {
                return;
            }
            if (ProductsList.SelectedItem is Products p)
            {
                ((MainWindow)Application.Current.MainWindow).ShowProductEdit(p.ID);
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowProductEdit(null);
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        /// <summary>
        /// Возврат к предыдущему действию.
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowLogin();
        }
    }
}