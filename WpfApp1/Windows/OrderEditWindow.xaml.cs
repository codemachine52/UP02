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
        List<OrderProduct> _parsedProducts = new List<OrderProduct>();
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
            _order = new Order();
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
                OrderUserCombo.ItemsSource = Core.Context.User.ToList();
                if (isNew == false)
                {
                    OrderStatusCombo.SelectedValue = _order.StatusID;
                    OrderPUPCombo.SelectedValue = _order.OrderPickupPointID;
                    OrderUserCombo.SelectedValue = _order.ClientID;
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
            OrderIDBlock.Visibility = Visibility.Visible;
            this.DataContext = _order;
            DeleteOrderButton.Visibility = Visibility.Visible;
            OrderArticleBox.Text = _order.OrderArticle;
            OrderDateBox.Text = _order.OrderDate.ToShortDateString();
            if(_order.DeliveryDate != null) OrderDeliveryDateBox.Text = _order.DeliveryDate.Value.ToShortDateString();
            OrderCodeBox.Text = _order.PickUpCode;
        }

        private bool CheckAndSaveData()
        {
            if (String.IsNullOrWhiteSpace(OrderDateBox.Text) || String.IsNullOrWhiteSpace(OrderArticleBox.Text) || String.IsNullOrWhiteSpace(OrderCodeBox.Text)
                || OrderPUPCombo.SelectedItem == null || OrderStatusCombo.SelectedItem == null || OrderUserCombo.SelectedItem == null)
            {
                MessageBox.Show("Введите корректные значения и убедитесь, что строки не пустые (кроме даты доставки)", "Ошибка валидации данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                if (_order.StatusID == 2 && String.IsNullOrWhiteSpace(OrderDeliveryDateBox.Text))
                {
                    return false;
                }
                return false;
            }
            if(!DateTime.TryParse(OrderDateBox.Text, out DateTime orderDate))
            {
                MessageBox.Show("Ошибка преобразования даты заказа.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            DateTime? orderDeliveryDate = null;
            if (!String.IsNullOrWhiteSpace(OrderDeliveryDateBox.Text))
            {
                if(!DateTime.TryParse(OrderDeliveryDateBox.Text, out DateTime parsedDelivery))
                {
                    MessageBox.Show("Ошибка преобразования даты доставки.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if(parsedDelivery < orderDate)
                {
                    MessageBox.Show("Ошибка введенных дат. Дата доставки не может быть раньше даты заказа.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                orderDeliveryDate = parsedDelivery;
            }
            //разделение артикула заказа
            string[] parts = OrderArticleBox.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToArray();
            if (parts.Length == 0 || parts.Length % 2 != 0) //пар должно быть четное кол-во: Артикул, количество...
            {
                MessageBox.Show("Ошибка! Пар должно быть четное количество! Формат ввода: артикул товара, количество. Исправьте поле артикул заказа, пример: (A112T34, 4)",
                    "Ошибка валидации артикула", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            var tempProducts = new List<OrderProduct>();
            for(int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                var product = Core.Context.Product.FirstOrDefault(p => p.Article.Equals(article));
                if(product == null)
                {
                    MessageBox.Show($"Товар с артикулом: {article} не найден в базе данных", "Ошибка поиска товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (!int.TryParse(parts[i+1], out int count) || count <= 0)
                {
                    MessageBox.Show("Ошибка преобразования количества! Проверьте введенные значения.", "Ошибка преобразования количества товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                tempProducts.Add(new OrderProduct
                {
                    ProductID = product.ID,
                    Product = product,
                    ProductCount = count
                });
            }
            _order.OrderDate = orderDate;
            _order.DeliveryDate = orderDeliveryDate;
            _order.StatusID = (int)OrderStatusCombo.SelectedValue;
            _order.OrderPickupPointID = (int)OrderPUPCombo.SelectedValue;
            _parsedProducts = tempProducts;
            _order.PickUpCode = OrderCodeBox.Text.Trim();
            _order.ClientID = (int)OrderUserCombo.SelectedValue;
            return true;
        }

        private void OrderSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if(!CheckAndSaveData()) return;

            try
            {
                if (isNew)
                {
                    Core.Context.Order.Add(_order);
                }
                else
                {
                    var oldItems = Core.Context.OrderProduct.Where(o => o.OrderID == _order.ID).ToList();
                    foreach (var item in oldItems)
                    {
                        Core.Context.OrderProduct.Remove(item);
                    }
                }
                foreach (var newItem in _parsedProducts)
                {
                    _order.OrderProduct.Add(newItem);
                }
                Core.Context.SaveChanges();
                MessageBox.Show("Успешное сохранение данных!", "Успешное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                if (isNew)
                {
                    Core.Context.Order.Remove(_order);
                }
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var ans = MessageBox.Show($"Вы действительно хотите удалить заказ с ID {_order.ID}?", "Запрос подтверждения удаления заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (ans != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                var ordInOrderProduct = Core.Context.OrderProduct.Where(op => op.OrderID == _order.ID).ToList();
                foreach (var item in ordInOrderProduct)
                {
                    Core.Context.OrderProduct.Remove(item);
                }
                Core.Context.Order.Remove(_order);
                Core.Context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка удаления заказа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
