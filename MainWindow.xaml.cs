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
using UP_0101.pages;

namespace UP_0101
{
    /// <summary>
    /// Главное окно: хедер с ФИО и навигация страниц через Frame.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }

        /// <summary>
        /// Окно входа — первое, что видит пользователь.
        /// </summary>
        public void ShowLogin()
        {
            Core.CurrentUser = null;
            HeaderPanel.Visibility = Visibility.Collapsed;
            Title = "ООО «Обувной магазин» — Вход";
            MainFrame.Navigate(new LoginPage());
        }

        /// <summary>
        /// Список товаров.
        /// </summary>
        public void ShowProducts()
        {
            UpdateHeader();
            Title = "ООО «Обувной магазин» — Список товаров";
            MainFrame.Navigate(new ProductsPage());
        }

        /// <summary>
        /// Форма товара: null = добавление, иначе редактирование.
        /// </summary>
        public void ShowProductEdit(int? id)
        {
            UpdateHeader();
            Title = id == null ? "ООО «Обувной магазин» — Добавление товара" : "ООО «Обувной магазин» — Редактирование товара";
            MainFrame.Navigate(new ProductEditPage(id));
        }

        /// <summary>
        /// Список заказов.
        /// </summary>
        public void ShowOrders()
        {
            UpdateHeader();
            Title = "ООО «Обувной магазин» — Список заказов";
            MainFrame.Navigate(new OrdersPage());
        }

        /// <summary>
        /// Форма заказа.
        /// </summary>
        public void ShowOrderEdit(int? id)
        {
            UpdateHeader();
            Title = id == null ? "ООО «Обувной магазин» — Добавление заказа" : "ООО «Обувной маагазин» — Редактирование заказа";
            MainFrame.Navigate(new OrderEditPage(id));
        }

        /// <summary>
        /// ФИО и роль в правом верхнем углу.
        /// </summary>
        private void UpdateHeader()
        {
            HeaderPanel.Visibility = Visibility.Visible;
            UserFioText.Text = $"{Core.CurrentUser?.FullName} ({Core.RoleName})";
        }

        /// <summary>
        /// Выход на главный экран — окно входа.
        /// </summary>
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
            => ShowLogin();
    }
}