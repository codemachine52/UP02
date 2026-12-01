using System;
using System.Collections.Generic;
using System.Linq;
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
                return Category?.Name;
            }
        }
        public string DiscountString
        {
            get
            {
                return "Cкидка:" + Discount + "%";
            }
        }
        public bool HasBigDiscount
        {
            get
            {
                return Discount > 15;
            }
        }
    }
}
