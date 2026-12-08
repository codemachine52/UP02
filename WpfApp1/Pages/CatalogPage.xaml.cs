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
            Title = "Каталог товаров — ООО «СтройМатериалы»";
        }

        public CatalogPage(User us)
        {
            InitializeComponent();
            _user = us;
            LoadData();
            Title = "Каталог товаров — ООО «СтройМатериалы»";
        }

        private void LoadData()
        {
            ProductsList.ItemsSource = products;
            if (_user != null)
            {
                this.DataContext = _user;
                LogoutButton.Visibility = Visibility.Visible;
                if (_user.RoleID == 1 || _user.RoleID == 2)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;
                    if (_user.RoleID == 1)
                    {
                        AddProductButton.Visibility = Visibility.Visible;
                    }
                    try
                    {
                        var manufList = Core.Context.Manufacturer.ToList();
                        manufList.Insert(0, new Manufacturer
                        {
                            ID = 0,
                            Name = "Все производители"
                        });
                        ManufacturerFilterCombo.ItemsSource = manufList;
                        ManufacturerFilterCombo.SelectedIndex = 0;
                        SortCombo.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Произошла ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void UpdateProducts()
        {
            if (products == null || FindProductBlock == null || SortCombo == null || ManufacturerFilterCombo == null)
            {
                return;
            }

            var newProd = products.AsEnumerable();
            var findStr = FindProductBlock.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(findStr))
            {
                newProd = newProd.Where(p =>
                    (p.Name ?? "").ToLower().Contains(findStr) ||
                    (p.CategoryName ?? "").ToLower().Contains(findStr) ||
                    (p.Article ?? "").ToLower().Contains(findStr) ||
                    (p.Description ?? "").ToLower().Contains(findStr) ||
                    (p.ManufacturerName ?? "").ToLower().Contains(findStr) ||
                    (p.SupplierName ?? "").ToLower().Contains(findStr) ||
                    (p.UnitOfMeasurement ?? "").ToLower().Contains(findStr));
            }

            // ID == 0 — пункт "Все производители", при нём фильтр не применяется
            if (ManufacturerFilterCombo.SelectedItem is Manufacturer selectedManufacturer && selectedManufacturer.ID != 0)
            {
                newProd = newProd.Where(p => p.ManufacturerID == selectedManufacturer.ID);
            }

            switch (SortCombo.SelectedIndex)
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
                case 5:
                    newProd = newProd.OrderBy(p => p.Discount);
                    break;
                case 6:
                    newProd = newProd.OrderByDescending(p => p.Discount);
                    break;
            }

            ProductsList.ItemsSource = newProd.ToList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void ManufacturerFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
            if (_user != null && (_user.RoleID == 1 || _user.RoleID == 2))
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

            if (!(ProductsList.SelectedItem is Product selectedProduct))
            {
                return;
            }

            ProductsList.SelectedItem = null;
            // ShowDialog блокирует главное окно — невозможно открыть два окна редактирования одновременно
            var editWindow = new ProductEditWindow(selectedProduct);
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var addProdWindow = new ProductEditWindow();
            if (addProdWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }
}
