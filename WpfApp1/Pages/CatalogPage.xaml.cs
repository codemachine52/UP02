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
                }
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
    }
}
