using ShopMangageMent.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Order
{
    internal class OrderModel
    {
        public CustomerModel Customer;
        public List<OrderItem> items = new List<OrderItem>();

        public OrderModel(CustomerModel customer, List<OrderItem> items)
        {
            Customer = customer;
            this.items = items;
        }
    }
}
