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
        Order _order;
        bool isNew = false;

        List<OrderProduct> _parsedProducts = new List<OrderProduct>();

        List<StatusOrder> statusOrders = Core.Context?.StatusOrder.ToList();
        List<User> users = Core.Context?.User.ToList();
        List<PickUpPoint> pickUpPoints = Core.Context?.PickUpPoint.ToList();
        public OrderEditWindow()
        {
            InitializeComponent();
            Title = "Добавление нового заказа";
            isNew = true;
            _order = new Order();
            LoadData();
        }

        public OrderEditWindow(Order selectedOrder)
        {
            InitializeComponent();
            _order = selectedOrder;
            Title = "Редактирование заказа";
            LoadData();
            DeleteOrderButton.Visibility = Visibility.Visible;
        }

        private void LoadComboBoxes()
        {
            try
            {
                OrderStatusCombo.ItemsSource = statusOrders;
                OrderUserCombo.ItemsSource = users;
                PVZCombo.ItemsSource = pickUpPoints;

                if (!isNew)
                {
                    OrderStatusCombo.SelectedValue = _order.StatusID;
                    OrderUserCombo.SelectedValue = _order.UserID;
                    PVZCombo.SelectedValue = _order.PickUpPointID;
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
            if (!isNew)
            {
                this.DataContext = _order;
                OrderArticleBox.Text = _order.OrderArticle;
                OrderDateBox.Text = _order.OrderDate.ToShortDateString();
                if(_order.DeliveryDate != null) OrderDeliveryDateBox.Text = _order.DeliveryDate.Value.ToShortDateString();
                OrderCodeBox.Text = _order.Code;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private bool CheckAndSaveData()
        {
            if (String.IsNullOrWhiteSpace(OrderArticleBox.Text) || String.IsNullOrWhiteSpace(OrderCodeBox.Text) || !DateTime.TryParse(OrderDateBox.Text, out DateTime ordDate) ||
                OrderStatusCombo.SelectedItem == null || OrderUserCombo.SelectedItem == null || PVZCombo.SelectedItem == null
                )
            {
                MessageBox.Show("Ошибка сохранения данных о заказе. Проверьте правильность введенных данных! Убедитесь, что все поля заполнены, а в соответствующие поля введены числа.",
                    "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            DateTime? orderDeliveryDate = null;
            if (!String.IsNullOrWhiteSpace(OrderDeliveryDateBox.Text))
            {
                if (!DateTime.TryParse(OrderDeliveryDateBox.Text, out DateTime parsedDelivery))
                {
                    MessageBox.Show("Ошибка преобразования даты доставки. Проверьте правильность введенной даты и попробуйте снова.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if(parsedDelivery < ordDate)
                {
                    MessageBox.Show("Ошибка. Дата доставки не может быть раньше даты заказа. Проверьте правильность введенной даты и попробуйте снова.", "Ошибка ввода данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                orderDeliveryDate = parsedDelivery;
            }

            string[] parts = OrderArticleBox.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(p=> p.Trim()).ToArray();

            if(parts.Length == 0 || parts.Length % 2 != 0)
            {
                MessageBox.Show("Ошибка! Проверьте правильность введенного артикула (формат: артикул товара, количество..)", "Ошибка заполнения артикула", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            var tempProducts = new List<OrderProduct>();
            for(int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                var product = Core.Context.Product.FirstOrDefault(p=> p.Article == article);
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
                tempProducts.Add(new OrderProduct { ProductID = product.ID, Product = product, CountProduct = count });
            }

            _order.OrderDate = ordDate;
            _order.DeliveryDate = orderDeliveryDate;
            _order.Code = OrderCodeBox.Text;
            _order.StatusID = (int)OrderStatusCombo.SelectedValue;
            _order.PickUpPointID = (int)PVZCombo.SelectedValue;
            _order.UserID = (int)OrderUserCombo.SelectedValue;
            _parsedProducts = tempProducts;
            return true;
        }

        private void OrderSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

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

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true) return;
            var answer = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                e.Cancel = true;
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
