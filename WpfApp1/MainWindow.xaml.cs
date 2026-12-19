using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Pages;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                var answ = MessageBox.Show("Вы уверены, что хотите вернуться назад?", "Возврат назад", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (answ != MessageBoxResult.Yes)
                {
                    return;
                }
                MainFrame.GoBack();
            }
        }

        private void MainFrame_ContentRendered(object sender, EventArgs e)
        {
            if (MainFrame.Content is AuthPage)
            {
                BackButton.Visibility = Visibility.Collapsed;
                while (MainFrame.CanGoBack)
                {
                    MainFrame.RemoveBackEntry();
                }
            }
            else
            {
                BackButton.Visibility = Visibility.Visible;
            }
            if (MainFrame.Content is Page currentPage)
            {
                this.Title = currentPage.Title;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var answ = MessageBox.Show("Вы уверены, что хотите выйти из программы?", "Закрытие приложения", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answ != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
