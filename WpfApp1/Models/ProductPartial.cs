using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace WpfApp1
{
    public partial class Product
    {
        public string ManufacturerName
        {
            get
            {
                return Manufacturer?.Name;
            }
        }
        public string SupplierName
        {
            get
            {
                return Supplier?.Name;
            }
        }
        public string CategoryName
        {
            get
            {
                return Category?.Name;
            }
        }
        public string DiscountString
        {
            get
            {
                return $"Скидка: {Discount}%";
            }
        }
        public bool HasBigDiscount
        {
            get
            {
                return Discount > 15;
            }
        }
        public bool HasDiscount
        {
            get
            {
                return Discount > 0;
            }
        }
        public string FinalPrice
        {
            get
            {
                if (Discount > 0)
                {
                    decimal result = Price - ((Price / 100) * Discount);
                    return $"{result:0.##}";
                }
                return string.Empty;
            }
        }
        public decimal FinalPriceDecimal
        {
            get
            {
                if (Discount > 0)
                {
                    decimal result = Price - ((Price / 100) * Discount);
                    return result;
                }
                else return Price;
            }
        }
        public string ProductHeader
        {
            get
            {
                return $"{CategoryName} | {Name}";
            }
        }
        public bool IsOutOfStock
        {
            get
            {
                return Quantity == 0;
            }
        }
        public BitmapImage ProductPhoto
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(Photo))
                {
                    string cleanPath = Photo.TrimStart('/', '\\');
                    string diskPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cleanPath);
                    // Сначала ищем на диске в папке рядом с .exe (свежие загруженные фото)
                    if (File.Exists(diskPath))
                    {
                        BitmapImage image = new BitmapImage();
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.UriSource = new Uri(diskPath);
                        image.EndInit();
                        return image;
                    }
                    // Если на диске нет — пробуем взять из встроенных ресурсов проекта
                    try
                    {
                        return new BitmapImage(new Uri($"pack://application:,,,/{cleanPath.Replace("\\", "/")}"));
                    }
                    catch { }
                }
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png")); //заглушка
            }
        }
    }
}
