using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WSUniversalLib;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Окно расчета закупочного объема товаров с использованием подключаемой библиотеки WSUniversalLib.dll
    /// </summary>
    public partial class PurchaseCalculationWindow : Window
    {
        private readonly Calculation _calculation = new Calculation();

        public PurchaseCalculationWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = Core.Context.Product.ToList();
                ProductCombo.ItemsSource = products;
                if (products.Any())
                {
                    ProductCombo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductCombo.SelectedItem is Product selected)
            {
                ProductInfoTitle.Text = $"{selected.Name} – {selected.Description}";
                ProductInfoCategory.Text = $"Категория: {selected.CategoryName} (ID: {selected.CategoryTypeID})";
                ProductInfoSupplier.Text = $"Поставщик: {selected.SupplierName} (ID: {selected.SupplierID})";
                ProductInfoPrice.Text = $"Базовая цена: {selected.Price:N2} руб.";
                ProductInfoDiscount.Text = $"Действующая скидка: {selected.Discount}%";
                ResultText.Text = "Нажмите «Рассчитать»";
            }
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductCombo.SelectedItem is Product selected))
            {
                MessageBox.Show("Выберите товар для расчета.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CountBox.Text.Trim(), out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное целое количество товара больше 0.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int result = _calculation.GetQuantityForOrder(
                selected.CategoryTypeID,
                selected.SupplierID,
                count,
                (float)selected.Price,
                (float)selected.Discount);

            if (result == -1)
            {
                ResultText.Text = "Ошибка расчета (-1)";
                MessageBox.Show("Невозможно выполнить расчет: проверьте корректность категории, поставщика, цены и скидки.",
                    "Ошибка расчета", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ResultText.Text = $"{result} усл. ед.";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
