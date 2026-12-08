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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        User _user = new User();
        List<Order> _orders = Core.Context?.Order.ToList();
        
        public OrdersPage(User us)
        {
            InitializeComponent();
            _user = us;
            LoadData();
        }

        private void LoadData()
        {
            this.DataContext = _user;
            OrdersList.ItemsSource = _orders;
            if(_user.RoleID == 1)
            {
                AddOrderButton.Visibility = Visibility.Visible;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void RefreshOrders()
        {
            _orders = Core.Context.Order.ToList();
            OrdersList.ItemsSource = _orders;
        }

        private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(_user.RoleID != 1)
            {
                OrdersList.SelectedItem = null;
                return;
            }

            if(!(OrdersList.SelectedItem is Order selectedOrder))
            {
                return;
            }

            OrdersList.SelectedItem = null;
            var editOrderWindow = new OrderEditWindow(selectedOrder);
            if(editOrderWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var addOrderWindow = new OrderEditWindow();
            if(addOrderWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }
    }
}
