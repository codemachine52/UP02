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
            Title = "Авторизация";
        }

        private void GuestAuthButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
            MessageBox.Show("Добро пожаловать! Вы вошли под ролью Гость", "Успешный вход под ролью гость", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool Auth(string login, string password)
        {
            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Ошибка! Заполните все необходимые поля.", "Ошибка незаполненных данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            var usInDB = Core.Context.User.FirstOrDefault(u=> u.Login == login);
            if(usInDB == null)
            {
                MessageBox.Show("Ошибка! Пользователь не найден в базе данных. Проверьте правильность логина", "Ошибка введенного логина", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            if (!(usInDB.Password.Equals(password)))
            {
                MessageBox.Show("Ошибка! Введен неверный пароль. Проверьте правильность данных", "Ошибка введенных данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            _user = usInDB;
            return true;
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            if(Auth(LoginEnterBox.Text, PasswordEnterBox.Password))
            {
                NavigationService.Navigate(new CatalogPage(_user));
                MessageBox.Show("Добро пожаловать!", "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
