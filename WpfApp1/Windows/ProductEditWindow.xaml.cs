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
using Microsoft.Win32;
using System.IO;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        Product _product = null;
        bool _isNew = false;
        string _selectedImagePath = string.Empty;
        bool _photoRemoved = false;
        public ProductEditWindow(Product prod)
        {
            InitializeComponent();
            _product = prod;
            LoadData();
            Title = "Редактирование товара";
        }
        public ProductEditWindow()
        {
            InitializeComponent();
            _isNew = true;
            _product = new Product();
            LoadComboBoxes();
            Title = "Добавление товара";
        }
        private void LoadData()
        {
            if (_product != null)
            {
                this.DataContext = _product;
                ProductIDBlock.Visibility = Visibility.Visible;
                DeleteProductButton.Visibility = Visibility.Visible;
                ProductArticleBox.Text = _product.Article;
                ProductNameBox.Text = _product.Name;
                ProductUnitBox.Text = _product.UnitOfMeasurement;
                ProductDiscountBox.Text = _product.Discount.ToString();
                ProductQuantityBox.Text = _product.Quantity.ToString();
                ProductDescriptionBox.Text = _product.Description;
                ProductPriceBox.Text = _product.Price.ToString();
                LoadComboBoxes();
            }
        }
        private void LoadComboBoxes()
        {
            try
            {
                CategoryComboBox.ItemsSource = Core.Context?.Category.ToList();
                ManufacturerComboBox.ItemsSource = Core.Context?.Manufacturer.ToList();
                SupplierComboBox.ItemsSource = Core.Context?.Supplier.ToList();

                if (!_isNew)
                {
                    CategoryComboBox.SelectedValue = _product.CategoryID;
                    ManufacturerComboBox.SelectedValue = _product.ManufacturerID;
                    SupplierComboBox.SelectedValue = _product.SupplierID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SelectProductImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog //открываем диалоговое окно с выбором фото
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png"
            };
            if(dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                _photoRemoved = false;
                try
                {
                    var preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad; //не блокирует файл на диске
                    preview.UriSource = new Uri(_selectedImagePath);
                    preview.EndInit();

                    ProductImage.Source = preview; //подгружаем выбранную картинку в фото на странице
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
                    _selectedImagePath = string.Empty;
                }
            }
        }
        private void DeleteOldPhoto()
        {
            if (!String.IsNullOrWhiteSpace(_product.Photo))
            {
                string oldRelative = _product.Photo.TrimStart('/', '\\');
                string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, oldRelative);

                if (!oldRelative.EndsWith("picture.png", StringComparison.OrdinalIgnoreCase) && File.Exists(oldFullPath)) //не удаляем заглушку
                {
                    File.Delete(oldFullPath);
                }
            }
        }
        private void SaveProductImage()
        {
            if (_photoRemoved)
            {
                DeleteOldPhoto();
                _product.Photo = null;
                return;
            }

            if(String.IsNullOrWhiteSpace(_selectedImagePath))
            {
                return;
            }
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesFolder); //если нет Images в папке программы то создаем

            string newFileName = $"{Guid.NewGuid()}.png"; //новое имя файла чтобы не было конфликта с имеющимися
            string newFullPath = Path.Combine(imagesFolder, newFileName);

            var original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(_selectedImagePath);
            original.EndInit();

            double scaleX = 300.0 / original.PixelWidth;
            double scaleY = 200.0 / original.PixelHeight;
            double scale = Math.Min(1.0, Math.Min(scaleX, scaleY));

            BitmapSource resized = new TransformedBitmap(original, new ScaleTransform(scale, scale)); //меняем размер фото

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resized));
            using (var stream = new FileStream(newFullPath, FileMode.Create)) //создание пустого файла на диске
            {
                encoder.Save(stream); //кладем фото в файл, созданный выше
            }

            DeleteOldPhoto();
            _product.Photo = $"/Images/{newFileName}";
        }

        private void ProductSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {
                SaveProductImage();
                if (_isNew)
                {
                    Core.Context.Product.Add(_product);
                }
                Core.Context.SaveChanges();
                MessageBox.Show("Спасибо! Данные успешно сохранены в базе.", "Удачное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}. Устраните ее и попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                if (_isNew)
                {
                    Core.Context.Product.Remove(_product);
                }
                return;
            }
        }

        private bool CheckAndSaveData()
        {
            string priceText = ProductPriceBox.Text.Trim().Replace(".", ",");
            if (String.IsNullOrWhiteSpace(ProductArticleBox.Text) || String.IsNullOrWhiteSpace(ProductNameBox.Text) ||
                String.IsNullOrWhiteSpace(ProductUnitBox.Text) || String.IsNullOrWhiteSpace(ProductDescriptionBox.Text) || 
                !int.TryParse(ProductDiscountBox.Text, out var productDiscount) || !int.TryParse(ProductQuantityBox.Text, out var productQuantity) ||
                !decimal.TryParse(priceText, out var productPrice) || productDiscount < 0 || productDiscount > 100 || productQuantity < 0 || productPrice < 0 ||
                CategoryComboBox.SelectedItem == null || ManufacturerComboBox.SelectedItem == null ||
                SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Введите корректные значения! Убедитесь, что все поля заполнены, а также числа неотрицательные и целые (кроме цены).", "Ошибка заполнения данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            _product.Name = ProductNameBox.Text;
            _product.Description = ProductDescriptionBox.Text;
            _product.Article = ProductArticleBox.Text;
            _product.UnitOfMeasurement = ProductUnitBox.Text;
            _product.Price = productPrice;
            _product.Discount = productDiscount;
            _product.Quantity = productQuantity;
            _product.CategoryID = (int)CategoryComboBox.SelectedValue;
            _product.SupplierID = (int)SupplierComboBox.SelectedValue;
            _product.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
            return true;
        }

        private void EditProductBackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(DialogResult == true)
            {
                return;
            }
            var result = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void ProductResetPhoto_Click(object sender, RoutedEventArgs e)
        {
            _photoRemoved = true;
            _selectedImagePath = null;
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if(Core.Context.OrderProduct.Any(op => op.ProductID == _product.ID))
            {
                MessageBox.Show("Нельзя удалить товар, который находится в заказе(ах).", "Запрет удаления товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show("Вы уверены, что хотите удалить товар?", "Запрос подтверждения", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                Core.Context.Product.Remove(_product);
                Core.Context.SaveChanges();
                DeleteOldPhoto();
                MessageBox.Show("Товар успешно удален.", "Успешное удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при удалении товара: {ex.Message}", "Ошибка при удалении", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
