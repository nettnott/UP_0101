using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.IO;

namespace UP_0101.converters
{
    internal class Converters
    {
        /// <summary>
        /// true, если число больше параметра (нужно для подсветки скидок).
        /// </summary>
        public class GreaterThanConverter : IValueConverter
        {
            public object Convert(object value, Type t, object parameter, CultureInfo c)
                => System.Convert.ToDouble(value, c) > System.Convert.ToDouble(parameter, c);

            public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
                => throw new NotImplementedException();
        }

        /// <summary>
        /// Итоговая цена с учётом скидки: цена * (100 - скидка) / 100.
        /// </summary>
        public class DiscountedPriceConverter : IValueConverter
        {
            public object Convert(object value, Type t, object parameter, CultureInfo c)
            {
                var p = (Products)value;
                double result = (double)p.Price * (1 - (double)p.Discount / 100);
                return result.ToString("0.00", c) + " ₽";
            }

            public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
                => throw new NotImplementedException();
        }

        /// <summary>
        /// Путь к фото из БД -> картинка; файла нет или путь пуст -> заглушка picture.png.
        /// OnLoad нужен, чтобы файл не блокировался (иначе его нельзя удалить при замене).
        /// </summary>
        public class ImageOrPlaceholderConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                string path = value as string;

                if (!string.IsNullOrWhiteSpace(path))
                {
                    string fileName = Path.GetFileName(path.Trim());
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                    string binPath = Path.Combine(baseDir, "images", fileName);
                    if (File.Exists(binPath))
                        return LoadBitmap(binPath);

                    string projectPath = Path.GetFullPath(Path.Combine(baseDir, @"..\..\images", fileName));
                    if (File.Exists(projectPath))
                        return LoadBitmap(projectPath);
                }

                return LoadBitmap("pack://application:,,,/images/picture.png");
            }

            private static BitmapImage LoadBitmap(string path)
            {
                var bmp = new BitmapImage();

                if (path.StartsWith("pack://"))
                {
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(path);
                    bmp.EndInit();
                }
                else
                {
                    using (var stream = File.OpenRead(path))
                    {
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = stream;
                        bmp.EndInit();
                    }
                }

                bmp.Freeze();
                return bmp;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
                => throw new NotImplementedException();
        }

        /// <summary>
        /// Собирает артикулы товаров заказа в одну строку.
        /// Использует явный join по полям, чтобы не зависеть от навигационных свойств EF.
        /// </summary>
        public class OrderArticlesConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is Orders order)
                {
                    var items = (from op in Core.Context.ProductsOrders
                                 join p in Core.Context.Products on op.ProductId equals p.Id
                                 where op.OrderId == order.Id
                                 select new { p.Article, op.Quantity })
                                .ToList()
                                .Select(x => $"{x.Article}, {x.Quantity}");

                    return string.Join(", ", items);
                }
                return string.Empty;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
                => throw new NotImplementedException();
        }

    }
}
