using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class Order
    {
        public string OrderStatusName
        {
            get
            {
                return Status?.Name;
            }
        }
        public string OrderPickUpPointAddress
        {
            get
            {
                return OrderPickUpPoint?.Address;
            }
        }
        public string OrderArticle
        {
            get
            {
                if (!Core.Context.OrderProduct.Any() || OrderProduct == null)
                {
                    return string.Empty;
                }
                return string.Join(", ", OrderProduct.Select(op => $"{op.Product?.Article}, {op.ProductCount}"));
            }
        }
    }
}
