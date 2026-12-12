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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        User _user = new User();
        public AuthPage()
        {
            InitializeComponent();
        }

        private bool Auth(string login, string password)
        {
            if(String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Ошибка! Все поля должны быть заполнены!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            var usInDb = Core.Context.User.FirstOrDefault(u => u.Login == login);
            if (usInDb == null)
            {
                MessageBox.Show("Ошибка! Пользователь с таким логином не найден в базе данных!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            if (!(usInDb.Password.Equals(password)))
            {
                MessageBox.Show("Ошибка! Проверьте правильность введенного пароля!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            _user = usInDb;
            return true;
        }
        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            if(!Auth(LoginBox.Text, PasswordEnterBox.Password))
            {
                return;
            }
            NavigationService.Navigate(new CatalogPage(_user));
            MessageBox.Show($"Добро пожаловать, {_user.FullName}", "Успешный вход в аккаунт", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void GuestAuthButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
