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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        List<Product> _products = Core.Context.Product.ToList();
        User _user = new User();
        public CatalogPage(User us)
        {
            InitializeComponent();
            ProductsList.ItemsSource = _products;
            _user = us;
        }
        public CatalogPage()
        {
            InitializeComponent();
            ProductsList.ItemsSource = _products;
        }
    }
}
