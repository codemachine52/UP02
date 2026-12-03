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
using System.Windows.Shapes;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        Product _product = null;
        bool _isNew = false;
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

        }

        private void ProductSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {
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
    }
}
