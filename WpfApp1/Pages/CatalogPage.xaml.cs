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
        User _user = null;
        List<Product> products = Core.Context.Product.ToList();
        public CatalogPage(User us)
        {
            InitializeComponent();
            _user = us;
            LoadData();
        }
        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
            UserNameBox.Text = "Гость";
        }

        private void LoadData()
        {
            ProductsList.ItemsSource = products;
            if(_user != null)
            {
                this.DataContext = _user;
                LogoutButton.Visibility = Visibility.Visible;
                if (_user.RoleID == 1 || _user.RoleID == 2)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;
                    CountSortCombo.SelectedIndex = 0;
                    LoadComboBoxes();
                    if(_user.RoleID == 1)
                    {
                        AddProductButton.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void LoadComboBoxes()
        {
            var manuf = Core.Context.Manufacturer?.ToList();
            manuf.Insert(0, new Manufacturer { Name = "Все производители"});
            ManufacturerCombo.ItemsSource = manuf;
            ManufacturerCombo.SelectedIndex = 0;
        }

        private void UpdateProducts()
        {
            if(CountSortCombo == null || ManufacturerCombo == null || FindBox == null)
            {
                return;
            }

            var prod = products.AsEnumerable();

            string findStr = FindBox.Text.Trim().ToLower();
            if (!String.IsNullOrWhiteSpace(findStr))
            {
                prod = prod.Where(p =>
                (p.Name ?? "").ToLower().Contains(findStr) || (p.ManufacturerName ?? "").ToLower().Contains(findStr) ||
                (p.Article ?? "").ToLower().Contains(findStr) || (p.UnitOfMeasure ?? "").ToLower().Contains(findStr) ||
                (p.SupplierName ?? "").ToLower().Contains(findStr) || (p.CategoryName ?? "").ToLower().Contains(findStr) ||
                (p.Description ?? "").ToLower().Contains(findStr)
                );
            }

            switch (CountSortCombo.SelectedIndex)
            {
                case 1:
                    prod = prod.OrderBy(r => r.Price);
                    break;
                case 2:
                    prod = prod.OrderByDescending(r => r.Price);
                    break;
            }

            if(ManufacturerCombo.SelectedItem is Manufacturer selectedManufacturer && selectedManufacturer.ID != 0)
            {
                prod = prod.Where(r=> r.ManufacturerID == selectedManufacturer.ID);
            }

            ProductsList.ItemsSource = prod.ToList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(_user));
        }

        private void CountSortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void ManufacturerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void FindBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void RefreshProducts()
        {
            products = Core.Context.Product.ToList();
            UpdateProducts();
        }

        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(_user == null || _user.RoleID != 1)
            {
                ProductsList.SelectedItem = null;
                return;
            }

            if(ProductsList.SelectedItem == null || !(ProductsList.SelectedItem is Product selectedProduct))
            {
                return;
            }

            ProductsList.SelectedItem = null;
            var editWindow = new ProductEditWindow(selectedProduct);
            if(editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new ProductEditWindow();
            if (addWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }
}
