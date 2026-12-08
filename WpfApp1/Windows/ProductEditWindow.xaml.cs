using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        Product _product = null;
        string _selectedImagePath = string.Empty;
        List<ProductCategory> _categories = Core.Context?.ProductCategory.ToList();
        List<Supplier> _suppliers = Core.Context?.Supplier.ToList();
        List<Manufacturer> _manufacturers = Core.Context?.Manufacturer.ToList();

        bool _isPhotoReset = false;

        bool isNew = false;
        
        public ProductEditWindow(Product selectedProd)
        {
            InitializeComponent();
            _product = selectedProd;
            LoadData();
            Title = "Редактирование товара";
            DeleteProductButton.Visibility = Visibility.Visible;
            ProductIDText.Visibility = Visibility.Visible;
        }

        public ProductEditWindow()
        {
            InitializeComponent();
            isNew = true;
            _product = new Product();
            LoadData();
            Title = "Добавление нового товара";
        }

        private void LoadData()
        {
            LoadComboBoxes();
            if (!isNew)
            {
                this.DataContext = _product;
                try
                {
                    ProductArticleBox.Text = _product.Article;
                    ProductNameBox.Text = _product.Name;
                    ProductUnitBox.Text = _product.UnitOfMeasurement;
                    ProductPriceBox.Text = _product.Price.ToString();
                    ProductDiscountBox.Text = _product.Discount.ToString();
                    ProductDescriptionBox.Text = _product.Description;
                    ProductQuantityBox.Text = _product.Quantity.ToString();

                    if(!(_categories.Any() || _suppliers.Any() || _manufacturers.Any()))
                    {
                        return;
                    }

                    CategoryCombo.SelectedValue = _product.CategoryID;
                    SupplierCombo.SelectedValue = _product.SupplierID;
                    ManufacturerCombo.SelectedValue = _product.ManufacturerID;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            else
            {
                ProdImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            }
        }

        private void LoadComboBoxes()
        {
            CategoryCombo.ItemsSource = _categories;
            SupplierCombo.ItemsSource = _suppliers;
            ManufacturerCombo.ItemsSource = _manufacturers;
        }

        private bool CheckAndSaveData()
        {
            if (String.IsNullOrWhiteSpace(ProductNameBox.Text) || String.IsNullOrWhiteSpace(ProductArticleBox.Text) || String.IsNullOrWhiteSpace(ProductUnitBox.Text) ||
                String.IsNullOrWhiteSpace(ProductPriceBox.Text) || !decimal.TryParse(ProductPriceBox.Text, out decimal ProdPrice) || ProdPrice < 0 || CategoryCombo.SelectedItem == null ||
                ManufacturerCombo.SelectedItem == null || SupplierCombo.SelectedItem == null || !int.TryParse(ProductDiscountBox.Text, out int ProdDiscount) || ProdDiscount < 0 || ProdDiscount > 100 ||
                !int.TryParse(ProductQuantityBox.Text, out int ProdQuantity) || ProdQuantity < 0 || 
                String.IsNullOrWhiteSpace(ProductDescriptionBox.Text))
            {
                MessageBox.Show("Ошибка сохранения данных о товаре. Проверьте правильность введенных данных! Убедитесь, что все поля заполнены, а в соответствующие поля введены числа.",
                    "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            _product.Name = ProductNameBox.Text;
            _product.Article = ProductArticleBox.Text;
            _product.UnitOfMeasurement = ProductUnitBox.Text;
            _product.Price = ProdPrice;
            _product.Quantity = ProdQuantity;
            _product.Discount = ProdDiscount;
            _product.Description = ProductDescriptionBox.Text;
            _product.SupplierID = (int)SupplierCombo.SelectedValue;
            _product.ManufacturerID = (int)ManufacturerCombo.SelectedValue;
            _product.CategoryID = (int)CategoryCombo.SelectedValue;

            return true;
        }

        private void ChangeProductPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            ChangePhoto();
        }

        private void ChangePhoto()
        {
            var dialogWindow = new OpenFileDialog
            {
                Title = "Выбор изображения для товара",
                Filter = "Изображения (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png"
            };

            _isPhotoReset = false;

            if (dialogWindow.ShowDialog() == true)
            {
                _selectedImagePath = dialogWindow.FileName;
                try
                {
                    var preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad;
                    preview.UriSource = new Uri(_selectedImagePath);
                    preview.EndInit();
                    ProdImage.Source = preview;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения изображения: {ex.Message}", "Ошибка сохранения изображения", MessageBoxButton.OK, MessageBoxImage.Error);
                    _selectedImagePath = string.Empty;
                }
            }
        }

        private void DeleteOldPhoto()
        {
            if (!String.IsNullOrWhiteSpace(_product.Image))
            {
                string oldPath = _product.Image.TrimStart('/', '\\');
                string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, oldPath);

                if(!oldPath.EndsWith("picture.png", StringComparison.OrdinalIgnoreCase) && File.Exists(oldFullPath))
                {
                    File.Delete(oldFullPath);
                }
            }
        }

        private void SaveProductImage()
        {
            if (_isPhotoReset)
            {
                DeleteOldPhoto();
                _product.Image = null;
                return;
            }
            if (String.IsNullOrWhiteSpace(_selectedImagePath)) return;

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesFolder); //если папки images нет то создаст
            string newFileName = $"{Guid.NewGuid()}.png";
            string newFullPath = Path.Combine(imagesFolder, newFileName);

            var original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(_selectedImagePath);
            original.EndInit();

            double scaleX = 300.0 / original.PixelWidth;
            double scaleY = 200.0 / original.PixelHeight;
            double scale = Math.Min(1.0, Math.Min(scaleX, scaleY));

            BitmapSource resized = new TransformedBitmap(original, new ScaleTransform(scale, scale)); //меняем размер фото под требования

            var encoder = new PngBitmapEncoder(); //создаем декодер
            encoder.Frames.Add(BitmapFrame.Create(resized)); //кладем изображение в декодер
            using (var stream = new FileStream(newFullPath, FileMode.Create)) //создание нового файла
            {
                encoder.Save(stream); //перемещение картинки в новый файл
            }

            DeleteOldPhoto();
            _product.Image = $"/Images/{newFileName}";
        }

        private void ResetProductPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            _isPhotoReset = true;
            _selectedImagePath = null;
            ProdImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
        }

        private void ProductSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if(!CheckAndSaveData()) return;

            try
            {
                SaveProductImage();
                if(isNew)
                {
                    Core.Context.Product.Add(_product);
                }
                Core.Context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены.", "Успешное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении данных: {ex.Message}", "Ошибка при сохранении данных", MessageBoxButton.OK, MessageBoxImage.Error);
                if (isNew) Core.Context.Product.Remove(_product);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true) return;
            var answer = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); //вызовет верхний метод закрытия, поэтому еще одно подтверждение выхода не нужно
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (Core.Context.OrderProduct.Any(op => op.ProductID == _product.ID))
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
