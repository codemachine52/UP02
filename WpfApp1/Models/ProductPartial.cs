using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace WpfApp1
{
    public partial class Product
    {
        public string ManufacturerName => Manufacturer?.Name;
        public string SupplierName => Supplier?.Name;
        public string CategoryName => CategoryType?.Name;
        public int Quantity => ProductSize?.Sum(ps => ps.Count) ?? 0;
        public bool HasBigDiscount => Discount > 15;
        public bool HasDiscount => Discount > 0;
        public bool IsOutOfStock => Quantity == 0;
        public decimal TotalPrice => Price - (Price * ((decimal)Discount / 100m));

        public BitmapImage ProductImage
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(Image))
                {
                    string cleanPath = Image.TrimStart('/', '\\');
                    string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cleanPath);

                    if (File.Exists(imagePath))
                    {
                        try
                        {
                            BitmapImage image = new BitmapImage();
                            image.BeginInit();
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.UriSource = new Uri(imagePath);
                            image.EndInit();
                            return image;
                        }
                        catch { }
                    }

                    try
                    {
                        string packPath = cleanPath.Replace('\\', '/');
                        if (!packPath.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
                        {
                            packPath = "Images/" + packPath;
                        }
                        return new BitmapImage(new Uri($"pack://application:,,,/{packPath}"));
                    }
                    catch { }
                }

                string fallbackDisk = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png");
                if (File.Exists(fallbackDisk))
                {
                    BitmapImage fb = new BitmapImage();
                    fb.BeginInit();
                    fb.CacheOption = BitmapCacheOption.OnLoad;
                    fb.UriSource = new Uri(fallbackDisk);
                    fb.EndInit();
                    return fb;
                }
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            }
        }
    }
}
