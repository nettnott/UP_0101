using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using UP_0101.services;

namespace UP_0101.pages
{
    /// <summary>
    /// Форма добавления/редактирования товара (только администратор).
    /// Форма открывается внутри одного Frame, поэтому два окна редактирования открыть нельзя.
    /// </summary>
    public partial class ProductEditPage : Page
    {
        private readonly Products _product;
        private string _newImagePath;

        public ProductEditPage(int? productId)
        {
            InitializeComponent();
            LoadDictionaries();

            if (productId == null)
            {
                // Добавление: ID не показываем, БД выдаст его сама (identity)
                DeleteButton.Visibility = Visibility.Collapsed;
                PhotoPreview.Source = (System.Windows.Media.ImageSource)new converters.ImageOrPlaceholderConverter()
                    .Convert(null, null, null, null);
                return;
            }

            _product = Core.Context.Products.Find(productId.Value);
            if (_product == null)
            {
                MessageBox.Show("Товар не найден в базе данных.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ((MainWindow)Application.Current.MainWindow).ShowProducts();
                return;
            }

            TitleText.Text = "Редактирование товара";
            IdText.Text = $"ID товара: {_product.Id} (только для чтения)";
            IdText.Visibility = Visibility.Visible;

            ArticleBox.Text = _product.Article;
            NameBox.Text = _product.Name;
            DescriptionBox.Text = _product.Description;
            CategoryCombo.SelectedValue = _product.ProductCategoryId;
            ProducerCombo.SelectedValue = _product.ProducerId;
            SupplierCombo.SelectedValue = _product.SupplierId;
            TypeCombo.SelectedValue = _product.ProductTypeId;
            SizeRangeCombo.SelectedValue = _product.SizeRangeId;
            SizeCombo.SelectedValue = _product.AvaliableSizesId;
            PriceBox.Text = _product.Price.ToString(CultureInfo.InvariantCulture);
            QuantityBox.Text = _product.QuantityOnStock.ToString();
            DiscountBox.Text = _product.Discount.ToString();
            PhotoPreview.Source = (System.Windows.Media.ImageSource)new converters.ImageOrPlaceholderConverter()
                .Convert(_product.Image, null, null, null);
        }

        /// <summary>
        /// Выпадающие списки из справочников БД.
        /// </summary>
        private void LoadDictionaries()
        {
            CategoryCombo.ItemsSource = Core.Context.ProductCategories.ToList();
            ProducerCombo.ItemsSource = Core.Context.Producers.ToList();
            SupplierCombo.ItemsSource = Core.Context.Suppliers.ToList();
            TypeCombo.ItemsSource = Core.Context.ProductTypes.ToList();
            SizeRangeCombo.ItemsSource = Core.Context.SizeRanges.ToList();
            SizeCombo.ItemsSource = Core.Context.AvaliableSizes.OrderBy(s => s.Size).ToList();
        }

        private void PickImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            { Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
            if (dialog.ShowDialog() != true) return;
            _newImagePath = dialog.FileName;
            PhotoPreview.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(_newImagePath));
        }

        /// <summary>
        /// Проверка ввода и сохранение товара в БД.
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(ArticleBox.Text)) errors.AppendLine("• не заполнен артикул");
            if (string.IsNullOrWhiteSpace(NameBox.Text)) errors.AppendLine("• не заполнено наименование");
            if (string.IsNullOrWhiteSpace(DescriptionBox.Text)) errors.AppendLine("• не заполнено описание");
            if (CategoryCombo.SelectedValue == null) errors.AppendLine("• не выбрана категория");
            if (ProducerCombo.SelectedValue == null) errors.AppendLine("• не выбран производитель");
            if (SupplierCombo.SelectedValue == null) errors.AppendLine("• не выбран поставщик");
            if (TypeCombo.SelectedValue == null) errors.AppendLine("• не выбран тип товара");
            if (SizeRangeCombo.SelectedValue == null) errors.AppendLine("• не выбран размерный ряд");
            if (SizeCombo.SelectedValue == null) errors.AppendLine("• не выбран размер");

            string article = ArticleBox.Text.Trim();
            int currentId = _product?.Id ?? 0;
            // Защита от дубликата артикула
            if (article.Length > 0 && Core.Context.Products.Any(p => p.Article == article && p.Id != currentId))
                errors.AppendLine("• товар с таким артикулом уже существует");

            if (!TryParseDecimal(PriceBox.Text, out decimal price) || price < 0)
                errors.AppendLine("• цена должна быть числом (можно с копейками) и не отрицательной");
            if (!int.TryParse(QuantityBox.Text.Trim(), out int quantity) || quantity < 0)
                errors.AppendLine("• количество должно быть целым неотрицательным числом");
            // Скидка в новой БД — целое число
            if (!int.TryParse(DiscountBox.Text.Trim(), out int discount) || discount < 0 || discount > 100)
                errors.AppendLine("• скидка должна быть целым числом от 0 до 100");

            if (errors.Length > 0)
            {
                MessageBox.Show("Исправьте ошибки в форме:\n" + errors, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var product = _product ?? new Products();
            product.Article = article;
            product.Name = NameBox.Text.Trim();
            product.Description = DescriptionBox.Text.Trim();
            product.ProductCategoryId = (int)CategoryCombo.SelectedValue;
            product.ProducerId = (int)ProducerCombo.SelectedValue;
            product.SupplierId = (int)SupplierCombo.SelectedValue;
            product.ProductTypeId = (int)TypeCombo.SelectedValue;
            product.SizeRangeId = (int)SizeRangeCombo.SelectedValue;
            product.AvaliableSizesId = (int)SizeCombo.SelectedValue;
            product.Price = price;
            product.QuantityOnStock = quantity;
            product.Discount = discount;

            // При замене фото старое удаляем из папки
            if (!string.IsNullOrEmpty(_newImagePath))
            {
                ImageService.DeleteImage(product.Image);
                product.Image = ImageService.SaveResizedImage(_newImagePath);
            }

            try
            {
                if (_product == null) Core.Context.Products.Add(product);
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Товар сохранён в базе данных.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            ((MainWindow)Application.Current.MainWindow).ShowProducts();
        }

        /// <summary>
        /// Разбор числа: принимаем и точку, и запятую.
        /// </summary>
        private static bool TryParseDecimal(string text, out decimal value)
            => decimal.TryParse(text.Trim().Replace(',', '.'),
                NumberStyles.Number, CultureInfo.InvariantCulture, out value);

        /// <summary>
        /// Удаление товара: товар, участвующий в заказах, удалить нельзя.
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить товар безвозвратно?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            if (Core.Context.ProductsOrders.Any(po => po.ProductId == _product.Id))
            {
                MessageBox.Show(
                    "Товар присутствует в заказе и не может быть удалён. " +
                    "Сначала удалите заказы с этим товаром.", "Запрет удаления",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var product = Core.Context.Products.Find(_product.Id);
                ImageService.DeleteImage(product.Image);
                Core.Context.Products.Remove(product);
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар.\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Товар удалён.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            ((MainWindow)Application.Current.MainWindow).ShowProducts();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => ((MainWindow)Application.Current.MainWindow).ShowProducts();
    }
}