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
        List<Order> orders = Core.Context.Order.ToList();
        public OrdersPage(User us)
        {
            InitializeComponent();
            _user = us;
            LoadData();
        }

        private void LoadData()
        {
            this.DataContext = _user;
            OrderList.ItemsSource = orders;
            LogoutButton.Visibility = Visibility.Visible;
            UserNameTextBlock.Visibility = Visibility.Visible;
            if(_user.RoleID == 4)
            {
                CreateNewOrderButton.Visibility = Visibility.Visible;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void RefreshOrders()
        {
            orders = Core.Context.Order.ToList();
            OrderList.ItemsSource = orders;
        }

        private void OrderList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrderList.SelectedItem == null || !(OrderList.SelectedItem is Order selectedOrder) || _user.RoleID != 4)
            {
                OrderList.SelectedItem = null;
                return;
            }
            OrderList.SelectedItem = null;
            var editOrderWindow = new OrderEditWindow(selectedOrder);
            if(editOrderWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }

        private void CreateNewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var createOrderWindow = new OrderEditWindow();
            if(createOrderWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }
    }
}
