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
        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
            UserNameBox.Text = "Гость";
            Title = "Каталог";
        }
        public CatalogPage(User us)
        {
            InitializeComponent();
            _user = us;
            LoadData();
            Title = "Каталог";
        }
        private void LoadData()
        {
            ProductsList.ItemsSource = products;
            if(_user != null)
            {
                this.DataContext = _user;
                LogoutButton.Visibility = Visibility.Visible;
                if(_user.RoleID == 1 || _user.RoleID == 2)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;
                    if(_user.RoleID == 1)
                    {
                        AddProductButton.Visibility = Visibility.Visible;
                    }
                    try
                    {
                        var SuppList = Core.Context.Supplier.ToList();
                        SuppList.Insert(0, new Supplier
                        {
                            ID = 0,
                            Name = "Все поставщики"
                        });
                        SupplierFilterCombo.ItemsSource = SuppList;
                        SupplierFilterCombo.SelectedValue = 0;
                        SortCombo.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Непредвиденная ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void UpdateProducts()
        {
            if (products == null || FindProductBlock == null || SortCombo == null || SupplierFilterCombo == null)
            {
                return;
            }

            var newProd = products.AsEnumerable();
            var findStr = FindProductBlock.Text.Trim().ToLower();

            if (!String.IsNullOrWhiteSpace(findStr))
            {
                newProd = newProd.Where(p =>
                (p.Name ?? "").ToLower().Contains(findStr) || (p.CategoryName ?? "").ToLower().Contains(findStr) ||
               (p.Article ?? "").ToLower().Contains(findStr) || (p.Description ?? "").ToLower().Contains(findStr) ||
               (p.ManufacturerName ?? "").ToLower().Contains(findStr) || (p.SupplierName ?? "").ToLower().Contains(findStr) ||
                (p.UnitOfMeasurement ?? "").ToLower().Contains(findStr)
                );
            }

            if (SupplierFilterCombo.SelectedItem is Supplier selectedSupplier && selectedSupplier.ID != 0) //id != 0 т.к. 0 ID в списке сделали все поставщики выше в коде.
            {
                newProd = newProd.Where(p => p.SupplierID == selectedSupplier.ID);
            }

            switch (SortCombo.SelectedIndex) //сортировка после фильтра лучше для скорости
            {
                case 1:
                    newProd = newProd.OrderBy(p => p.Price);
                    break;
                case 2:
                    newProd = newProd.OrderByDescending(p => p.Price);
                    break;
                case 3:
                    newProd = newProd.OrderBy(p => p.Quantity);
                    break;
                case 4:
                    newProd = newProd.OrderByDescending(p => p.Quantity);
                    break;
            }

            ProductsList.ItemsSource = newProd.ToList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void SupplierFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void FindProductBlock_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if(_user.RoleID == 1 || _user.RoleID == 2)
            {
                NavigationService.Navigate(new OrdersPage(_user));
            }
        }

        private void RefreshProducts()
        {
            products = Core.Context.Product.ToList();
            UpdateProducts();
        }

        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_user == null || _user.RoleID != 1)
            {
                ProductsList.SelectedItem = null;
                return;
            }


            if (ProductsList.SelectedItem == null || !(ProductsList.SelectedItem is Product selectedProduct))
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
            var addProdWindow = new ProductEditWindow();
            if(addProdWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }
}
