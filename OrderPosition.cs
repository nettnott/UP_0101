using System.ComponentModel;

namespace UP_0101
{
    /// <summary>
    /// Строка таблицы "Позиции заказа" на форме редактирования.
    /// Это временная модель для интерфейса, а не сущность базы данных.
    /// </summary>
    public class OrderPosition : INotifyPropertyChanged
    {
        private Products _product;

        public Products Product
        {
            get => _product;
            set { _product = value; OnPropertyChanged(nameof(Article)); }
        }

        public string Article => _product?.Article ?? "";

        private string _quantity = "1";

        public string Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}