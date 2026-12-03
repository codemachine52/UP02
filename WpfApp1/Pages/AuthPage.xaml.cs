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
        public bool Auth(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все необходимые поля.", "Ошибка входа с пустыми полями", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            try
            {
                var usInDB = Core.Context.User.FirstOrDefault(u => u.Login == login);
                if (usInDB == null || usInDB.Login != login)
                {
                    MessageBox.Show("Такого пользователя нет в системе. Проверьте правильность логина", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (usInDB.Password != password)
                {
                    MessageBox.Show("Пароль не совпадает. Проверьте правильность данных", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;

                }
                _user = usInDB;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обращения к базе данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void AuthEnterButton_Click(object sender, RoutedEventArgs e)
        {
            if(Auth(LoginText.Text, PasswordText.Password))
            {
                MessageBox.Show($"Успешный вход! Добро пожаловать, {_user.Name}", "Вход удался", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_user != null)
                {
                    NavigationService.Navigate(new CatalogPage(_user));
                }
            }
        }

        private void GuestEnterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
