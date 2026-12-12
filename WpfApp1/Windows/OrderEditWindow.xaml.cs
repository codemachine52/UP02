using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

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

        List<OrderStatus> _statusOrders = Core.Context?.OrderStatus.ToList();
        List<User> _users = Core.Context?.User.ToList();
        List<PickupPoint> _pickupPoints = Core.Context?.PickupPoint.ToList();

        public OrderEditWindow()
        {
            InitializeComponent();
            isNew = true;
            _order = new Order();
            DeleteOrderButton.Visibility = Visibility.Collapsed;
            Title = "Добавление нового заказа";
            LoadData();
        }

        public OrderEditWindow(Order selectedOrder)
        {
            InitializeComponent();
            _order = selectedOrder;
            DeleteOrderButton.Visibility = Visibility.Visible;
            Title = "Редактирование заказа";
            LoadData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                OrderStatusCombo.ItemsSource = _statusOrders;
                OrderUserCombo.ItemsSource = _users;
                PVZCombo.ItemsSource = _pickupPoints;

                if (!isNew)
                {
                    OrderStatusCombo.SelectedValue = _order.OrderStatusID;
                    OrderUserCombo.SelectedValue = _order.UserID;
                    PVZCombo.SelectedValue = _order.PickupPointID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
                if (_order.DeliveryDate != null)
                {
                    OrderDeliveryDateBox.Text = _order.DeliveryDate.Value.ToShortDateString();
                }
                OrderCodeBox.Text = _order.Code;
            }
            else
            {
                OrderDateBox.Text = DateTime.Today.ToShortDateString();
            }
        }

        private bool CheckAndSaveData()
        {
            if (String.IsNullOrWhiteSpace(OrderArticleBox.Text) ||
                String.IsNullOrWhiteSpace(OrderCodeBox.Text) ||
                !DateTime.TryParse(OrderDateBox.Text.Trim(), out DateTime ordDate) ||
                OrderStatusCombo.SelectedItem == null ||
                OrderUserCombo.SelectedItem == null ||
                PVZCombo.SelectedItem == null)
            {
                MessageBox.Show("Ошибка сохранения данных о заказе. Проверьте, что все обязательные поля заполнены, а дата заказа введена в формате ДД.ММ.ГГГГ.",
                    "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            DateTime? orderDeliveryDate = null;
            if (!String.IsNullOrWhiteSpace(OrderDeliveryDateBox.Text))
            {
                if (!DateTime.TryParse(OrderDeliveryDateBox.Text.Trim(), out DateTime parsedDelivery))
                {
                    MessageBox.Show("Ошибка преобразования даты доставки. Проверьте правильность введенной даты (ДД.ММ.ГГГГ) и попробуйте снова.",
                        "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (parsedDelivery < ordDate)
                {
                    MessageBox.Show("Ошибка! Дата доставки не может быть раньше даты оформления заказа.",
                        "Ошибка ввода данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                orderDeliveryDate = parsedDelivery;
            }

            string[] parts = OrderArticleBox.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .ToArray();

            if (parts.Length == 0 || parts.Length % 2 != 0)
            {
                MessageBox.Show("Ошибка! Проверьте формат артикула заказа (пример: А112Т4, 2, F635R4, 1).",
                    "Ошибка заполнения артикула", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            var tempProducts = new List<OrderProduct>();
            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                var product = Core.Context.Product.FirstOrDefault(p => p.Article == article);
                if (product == null)
                {
                    MessageBox.Show($"Товар с артикулом «{article}» не найден в базе данных.",
                        "Ошибка поиска товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                if (!int.TryParse(parts[i + 1], out int count) || count <= 0)
                {
                    MessageBox.Show($"Некорректное количество для товара «{article}». Количество должно быть целым числом больше 0.",
                        "Ошибка количества товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                // Если один и тот же артикул указан в строке дважды — суммируем количество
                var existing = tempProducts.FirstOrDefault(tp => tp.ProductID == product.ID);
                if (existing != null)
                {
                    existing.CountProduct += count;
                }
                else
                {
                    tempProducts.Add(new OrderProduct
                    {
                        ProductID = product.ID,
                        Product = product,
                        CountProduct = count
                    });
                }
            }

            _order.OrderDate = ordDate;
            _order.DeliveryDate = orderDeliveryDate;
            _order.Code = OrderCodeBox.Text.Trim();
            _order.OrderStatusID = (int)OrderStatusCombo.SelectedValue;
            _order.PickupPointID = (int)PVZCombo.SelectedValue;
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
                    var oldItems = Core.Context.OrderProduct.Where(op => op.OrderID == _order.ID).ToList();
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
                MessageBox.Show("Данные о заказе успешно сохранены.", "Успешное сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении заказа: {ex.Message}", "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                if (isNew)
                {
                    Core.Context.Order.Remove(_order);
                }
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show($"Вы действительно хотите удалить заказ № {_order.ID}?", "Подтверждение удаления заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var orderProducts = Core.Context.OrderProduct.Where(op => op.OrderID == _order.ID).ToList();
                foreach (var item in orderProducts)
                {
                    Core.Context.OrderProduct.Remove(item);
                }

                Core.Context.Order.Remove(_order);
                Core.Context.SaveChanges();

                MessageBox.Show("Заказ успешно удален.", "Успешное удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка удаления заказа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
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
    }
}
