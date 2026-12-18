using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP_0101.services
{
    /// <summary>
    /// Сохранение фото товара: ограничение 300x200, папка images рядом с приложением.
    /// </summary>
    public static class ImageService
    {
        public static string SaveResizedImage(string sourcePath)
        {
            string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(directory);
            string fileName = Guid.NewGuid().ToString("N") + ".png";

            var source = new BitmapImage();
            source.BeginInit();
            source.CacheOption = BitmapCacheOption.OnLoad;
            source.UriSource = new Uri(sourcePath);
            source.EndInit();

            // Уменьшаем с сохранением пропорций, чтобы вписать в 300x200
            double scale = Math.Min(300.0 / source.PixelWidth, 200.0 / source.PixelHeight);
            if (scale > 1)
                scale = 1;
            var resized = new TransformedBitmap(source, new ScaleTransform(scale, scale));

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resized));
            using (var stream = File.Create(Path.Combine(directory, fileName)))
                encoder.Save(stream);

            return Path.Combine("images", fileName);
        }

        /// <summary>
        /// Удаляет старое фото при замене.
        /// </summary>
        public static void DeleteImage(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;
            string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (File.Exists(full))
                File.Delete(full);
        }
    }
}