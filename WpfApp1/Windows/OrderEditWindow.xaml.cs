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
using System.Windows.Shapes;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        Order _order = null;
        bool isNew = false;
        public OrderEditWindow(Order ord)
        {
            InitializeComponent();
            _order = ord;
            LoadData();
            Title = "Редактирование заказа";
        }
        public OrderEditWindow()
        {
            InitializeComponent();
            isNew = true;
            LoadData();
            Title = "Создание заказа";
        }

        private void EditOrderBackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true)
            {
                return;
            }
            var result = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                OrderStatusCombo.ItemsSource = Core.Context?.Status.ToList();
                OrderPUPCombo.ItemsSource = Core.Context?.OrderPickUpPoint.ToList();
                if (isNew == false)
                {
                    OrderStatusCombo.SelectedValue = _order.StatusID;
                    OrderPUPCombo.SelectedValue = _order.OrderPickupPointID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            LoadComboBoxes();
            if(isNew == true)
            {
                return;
            }
            OrderArticleBox.Text = _order.OrderArticle;
            OrderDateBox.Text = _order.OrderDate.ToShortDateString();
            if(_order.DeliveryDate != null) OrderDeliveryDateBox.Text = _order.DeliveryDate.ToString();
        }

        private void OrderSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
