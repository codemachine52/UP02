using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class Order
    {
        public string Status
        {
            get
            {
                return OrderStatus?.Name;
            }
        }
        public string PickUpPointName
        {
            get
            {
                return PickupPoint?.Address;
            }
        }
        public string OrderArticle
        {
            get
            {
                if(!OrderProduct.Any() || OrderProduct == null)
                {
                    return string.Empty;
                }
                return string.Join(", ", OrderProduct.Select(op=> $"{op.Product?.Article}, {op.CountProduct}"));
            }
        }
    }
}