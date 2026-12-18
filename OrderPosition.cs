using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_0101
{
    /// <summary>
    /// Строка-позиция товара в форме заказа (связывает артикул и количество).
    /// Не является сущностью БД — это временная модель для DataGrid на форме.
    /// </summary>
    public class OrderPosition
    {
        /// <summary>
        /// ID выбранного товара (null = товар не выбран).
        /// </summary>
        public int? ProductID { get; set; }

        /// <summary>
        /// Количество в виде строки, чтобы проверить ввод перед сохранением.
        /// </summary>
        public string Quantity { get; set; } = "1";
    }
}