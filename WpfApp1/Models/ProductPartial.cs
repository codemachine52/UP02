using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class Product
    {
        public string CategoryName
        {
            get
            {
                return ProductCategory?.Name;
            }
        }
        public string ManufacturerName
        {
            get
            {
                return Manufacturer?.Name;
            }
        }
        public string SupplierName
        {
            get
            {
                return Supplier?.Name;
            }
        }
        public bool HasDiscount
        {
            get
            {
                return Discount > 0;
            }
        }
        public bool HasBigDiscount
        {
            get
            {
                return Discount > 17;
            }
        }
        public bool IsOutOfStock
        {
            get
            {
                return Quantity == 0;
            }
        }
        public decimal TotalPrice
        {
            get
            {
                return Price - (Price * (decimal)(Discount / 100.0));
            }
        }
    }
}
