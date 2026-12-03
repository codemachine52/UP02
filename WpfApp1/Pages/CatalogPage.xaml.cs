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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Windows;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        List<Product> _products = Core.Context.Product.ToList();
        User _user = new User();
        public CatalogPage(User us)
        {
            InitializeComponent();
            _user = us;
            this.DataContext = _user;
            LoadData();
            
        }
        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            ProductsList.ItemsSource = _products;
            if (_user != null && _user.Role != null)
            {
                LogoutButton.Visibility = Visibility.Visible;
                UserNameTextBlock.Visibility = Visibility.Visible;
                if (_user.RoleID == 3 || _user.RoleID == 4)
                {
                    OrdersShowButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;
                    if (_user.RoleID == 4)
                    {
                        AddProductButton.Visibility = Visibility.Visible;
                    }
                }
            }
            else
            {
                UserNameTextBlock.Visibility= Visibility.Visible;
                UserNameTextBlock.Text = "Гость";
            }
        }

        private void OrdersShowButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(_user));
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void UpdateProducts()
        {
            if (ProductsList == null || DiscountComboBox == null || SortComboBox == null)
            {
                return;
            }
            var result = _products.AsEnumerable();

            string search = SearchTextBox.Text.Trim().ToLower();
            if (!String.IsNullOrWhiteSpace(search))
            {
                result = result.Where(r => (r.Name ?? "").ToLower().Contains(search) ||
                (r.ManufacturerName ?? "").ToLower().Contains(search) ||
                (r.SupplierName ?? "").ToLower().Contains(search) || 
                (r.CategoryName ?? "").ToLower().Contains(search) ||
                (r.Description ?? "").ToLower().Contains(search) ||
                (r.UnitOfMeasurement ?? "").ToLower().Contains(search) ||
                (r.Article?? "").ToLower().Contains(search)
                );
            }
            switch (DiscountComboBox.SelectedIndex)
            {
                case 1:
                    result = result.Where(r => r.Discount >= 0 && r.Discount < 12);
                    break;
                case 2:
                    result = result.Where(r => r.Discount >= 12 && r.Discount < 19);
                    break;
                case 3:
                    result = result.Where(r => r.Discount >= 19);
                    break;
            }
            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(r => r.Quantity);
                    break;
                case 2:
                    result = result.OrderByDescending(r => r.Quantity);
                    break;
                case 3:
                    result = result.OrderBy(r => r.FinalPriceDecimal);
                    break;
                case 4:
                    result = result.OrderByDescending(r => r.FinalPriceDecimal);
                    break;
                case 5:
                    result = result.OrderBy(r => r.Discount);
                    break;
                case 6:
                    result = result.OrderByDescending(r => r.Discount);
                    break;
            }
            ProductsList.ItemsSource = result.ToList();
        }
        private void RefreshProducts()
        {
            _products = Core.Context.Product.ToList();
            UpdateProducts();
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void DiscountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(_user ==  null || _user.Role == null || _user.RoleID != 4)
            {
                ProductsList.SelectedItem = null;
                return;
            }
            if(!(ProductsList.SelectedItem is Product prod))
            {
                return;
            }
            ProductsList.SelectedItem = null;

            var editWindow = new Windows.ProductEditWindow(prod);
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new Windows.ProductEditWindow();
            if (addWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }
}
