using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Windows;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        User _user = null;
        List<Order> _orders = Core.Context.Order.ToList();

        public OrdersPage(User us)
        {
            InitializeComponent();
            _user = us;
            Title = "Заказы";
            LoadData();
        }

        private void LoadData()
        {
            this.DataContext = _user;
            LogoutButton.Visibility = Visibility.Visible;
            OrdersList.ItemsSource = _orders;

            if (_user != null && _user.RoleID == 1)
            {
                AddOrderButton.Visibility = Visibility.Visible;
            }
        }

        private void RefreshOrders()
        {
            _orders = Core.Context.Order.ToList();
            OrdersList.ItemsSource = _orders;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_user == null || _user.RoleID != 1)
            {
                OrdersList.SelectedItem = null;
                return;
            }

            if (!(OrdersList.SelectedItem is Order selectedOrder))
            {
                return;
            }

            OrdersList.SelectedItem = null;
            var editWindow = new OrderEditWindow(selectedOrder);
            if (editWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new OrderEditWindow();
            if (addWindow.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }
    }
}