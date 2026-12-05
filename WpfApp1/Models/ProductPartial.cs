using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class Product
    {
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
        public string CategoryName
        {
            get
            {
                return CategoryType?.Name;
            }
        }
        public int Quantity
        {
            get
            {
                return ProductSize.Count;
            }
        }
        public bool HasBigDiscount
        {
            get
            {
                return Discount > 15;
            }
        }
        public bool HasDiscount
        {
            get
            {
                return Discount > 0;
            }
        }
        public string TotalPrice
        {
            get
            {
                if(Discount > 0)
                {
                    var newPrice = Price - (Price * ((decimal)Discount / 100));
                    return newPrice.ToString();
                }
                return string.Empty;
            }
        }
    }
}
