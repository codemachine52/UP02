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
        public ProductEditWindow(Product prod)
        {
            InitializeComponent();
            _product = prod;
            LoadData();
        }
        public ProductEditWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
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
                CategoryComboBox.SelectedValue = _product.CategoryID;
                ManufacturerComboBox.ItemsSource = Core.Context?.Manufacturer.ToList();
                ManufacturerComboBox.SelectedValue = _product.ManufacturerID;
                SupplierComboBox.ItemsSource = Core.Context?.Supplier.ToList();
                SupplierComboBox.SelectedValue = _product.SupplierID;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SelectProductImageButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
