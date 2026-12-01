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
        User user = new User();
        public AuthPage()
        {
            InitializeComponent();
        }
        public bool Auth(string login, string password)
        {
            var usInDB = Core.Context.User.FirstOrDefault(u  => u.Login == login);
            if (usInDB == null)
            {
                MessageBox.Show("Такого пользователя нет в системе.");
                return false;
            }
            if (usInDB.Login == login)
            {
                if (usInDB.Password == password)
                {
                    user = usInDB;
                    return true;
                }
                else return false;
            }
            else return false;
        }

        private void AuthEnterButton_Click(object sender, RoutedEventArgs e)
        {
            if(!Auth(LoginText.Text, PasswordText.Password))
            {
                MessageBox.Show("Ошибка входа! Проверьте правильность данных!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Успешный вход! Добро пожаловать!", "Вход удался", MessageBoxButton.OK, MessageBoxImage.Information);
                if (user != null)
                {
                    NavigationService.Navigate(new CatalogPage(user));
                }
            }
        }

        private void GuestEnterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
