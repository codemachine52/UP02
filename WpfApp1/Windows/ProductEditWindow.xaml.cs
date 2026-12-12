using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        Product _product = null;
        string _selectedImagePath = string.Empty;
        bool _isPhotoReset = false;
        bool isNew = false;
        int _newQuantity = 0;

        List<CategoryType> _categories = Core.Context?.CategoryType.ToList();
        List<Supplier> _suppliers = Core.Context?.Supplier.ToList();
        List<Manufacturer> _manufacturers = Core.Context?.Manufacturer.ToList();

        public ProductEditWindow(Product selectedProd)
        {
            InitializeComponent();
            _product = selectedProd;
            DeleteProductButton.Visibility = Visibility.Visible;
            Title = "Редактирование товара";
            LoadData();
        }

        public ProductEditWindow()
        {
            InitializeComponent();
            isNew = true;
            _product = new Product();
            ProductIdLabel.Visibility = Visibility.Collapsed;
            ProductIdBox.Visibility = Visibility.Collapsed;
            DeleteProductButton.Visibility = Visibility.Collapsed;
            Title = "Добавление нового товара";
            LoadData();
        }

        private void LoadData()
        {
            LoadComboBoxes();
            if (!isNew)
            {
                this.DataContext = _product;
                try
                {
                    ProductIdBox.Text = _product.ID.ToString();
                    ProductArticleBox.Text = _product.Article;
                    ProductNameBox.Text = _product.Name;
                    ProductUnitBox.Text = _product.UnitOfMeasure;
                    ProductPriceBox.Text = _product.Price.ToString();
                    ProductDiscountBox.Text = _product.Discount.ToString();
                    ProductDescriptionBox.Text = _product.Description;
                    ProductQuantityBox.Text = _product.Quantity.ToString();

                    CategoryCombo.SelectedValue = _product.CategoryTypeID;
                    SupplierCombo.SelectedValue = _product.SupplierID;
                    ManufacturerCombo.SelectedValue = _product.ManufacturerID;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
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
            string sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            string priceStr = ProductPriceBox.Text.Trim().Replace(".", sep).Replace(",", sep);
            string discountStr = ProductDiscountBox.Text.Trim().Replace(".", sep).Replace(",", sep);

            if (String.IsNullOrWhiteSpace(ProductNameBox.Text) ||
                String.IsNullOrWhiteSpace(ProductArticleBox.Text) ||
                String.IsNullOrWhiteSpace(ProductUnitBox.Text) ||
                !decimal.TryParse(priceStr, out decimal prodPrice) || prodPrice < 0 ||
                CategoryCombo.SelectedItem == null ||
                ManufacturerCombo.SelectedItem == null ||
                SupplierCombo.SelectedItem == null ||
                !double.TryParse(discountStr, out double prodDiscount) || prodDiscount < 0 || prodDiscount > 100 ||
                !int.TryParse(ProductQuantityBox.Text.Trim(), out int prodQuantity) || prodQuantity < 0 ||
                String.IsNullOrWhiteSpace(ProductDescriptionBox.Text))
            {
                MessageBox.Show("Ошибка сохранения данных о товаре. Проверьте правильность введенных данных! Убедитесь, что все поля заполнены, цена и количество не отрицательные, а скидка от 0 до 100.",
                    "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            _product.Name = ProductNameBox.Text.Trim();
            _product.Article = ProductArticleBox.Text.Trim();
            _product.UnitOfMeasure = ProductUnitBox.Text.Trim();
            _product.Price = Math.Round(prodPrice, 2);
            _product.Discount = prodDiscount;
            _product.Description = ProductDescriptionBox.Text.Trim();
            _product.SupplierID = (int)SupplierCombo.SelectedValue;
            _product.ManufacturerID = (int)ManufacturerCombo.SelectedValue;
            _product.CategoryTypeID = (int)CategoryCombo.SelectedValue;

            // Размерный ряд подбирается автоматически по категории (1 = Женская 36-41, 2 = Мужская 40-45)
            _product.SizeRangeID = _product.CategoryTypeID == 1 ? 1 : 2;
            _newQuantity = prodQuantity;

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

            if (dialogWindow.ShowDialog() == true)
            {
                try
                {
                    var preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad;
                    preview.UriSource = new Uri(dialogWindow.FileName);
                    preview.EndInit();

                    // Проверяем ограничение 300x200 без ручного сжатия — неподходящее фото не ставим
                    if (preview.PixelWidth > 300 || preview.PixelHeight > 200)
                    {
                        MessageBox.Show($"Изображение не подходит под требования! Максимально допустимый размер — 300x200 пикселей, а выбранный файл имеет размер {preview.PixelWidth}x{preview.PixelHeight} пикселей.",
                            "Недопустимый размер изображения", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _selectedImagePath = dialogWindow.FileName;
                    _isPhotoReset = false;
                    ProdImage.Source = preview;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка загрузки изображения", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteOldPhoto()
        {
            if (!String.IsNullOrWhiteSpace(_product.Image))
            {
                string oldPath = _product.Image.TrimStart('/', '\\');
                string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, oldPath);

                if (!oldPath.EndsWith("picture.png", StringComparison.OrdinalIgnoreCase) && File.Exists(oldFullPath))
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

            if (String.IsNullOrWhiteSpace(_selectedImagePath))
            {
                return;
            }

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesFolder);

            string ext = Path.GetExtension(_selectedImagePath);
            string newFileName = $"{Guid.NewGuid()}{ext}";
            string newFullPath = Path.Combine(imagesFolder, newFileName);

            File.Copy(_selectedImagePath, newFullPath, true);
            DeleteOldPhoto();
            _product.Image = $"/Images/{newFileName}";
        }

        private void ResetProductPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            _isPhotoReset = true;
            _selectedImagePath = string.Empty;
            ProdImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
        }

        private void UpdateProductStock()
        {
            // Базовый размер из справочника Size (1 = 37 для женской обуви, 4 = 42 для мужской)
            int defaultSizeId = _product.CategoryTypeID == 1 ? 1 : 4;

            if (isNew)
            {
                _product.ProductSize.Add(new ProductSize
                {
                    SizeID = defaultSizeId,
                    Count = _newQuantity
                });
            }
            else if (_newQuantity != _product.Quantity)
            {
                var existingSizes = _product.ProductSize.ToList();
                if (existingSizes.Count > 0)
                {
                    existingSizes[0].Count = _newQuantity;
                    for (int i = 1; i < existingSizes.Count; i++)
                    {
                        Core.Context.ProductSize.Remove(existingSizes[i]);
                    }
                }
                else
                {
                    _product.ProductSize.Add(new ProductSize
                    {
                        SizeID = defaultSizeId,
                        Count = _newQuantity
                    });
                }
            }
        }

        private void ProductSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {
                SaveProductImage();
                if (isNew)
                {
                    Core.Context.Product.Add(_product);
                }
                UpdateProductStock();
                Core.Context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены.", "Успешное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении данных: {ex.Message}", "Ошибка при сохранении данных", MessageBoxButton.OK, MessageBoxImage.Error);
                if (isNew)
                {
                    Core.Context.Product.Remove(_product);
                }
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
            this.Close();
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
                // Сначала удаляем связанные записи остатков из ProductSize (FK_ProductSize_Product)
                var sizesToDelete = Core.Context.ProductSize.Where(ps => ps.ProductID == _product.ID).ToList();
                foreach (var ps in sizesToDelete)
                {
                    Core.Context.ProductSize.Remove(ps);
                }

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
