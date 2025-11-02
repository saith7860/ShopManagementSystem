using ShopMangageMent.Customer;
using ShopMangageMent.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Order
{
    internal class OrderService
    {
        private CustomerService _customerService = new CustomerService();
        private ProductService _productService = new ProductService();
        private OrderRepo _repo = new OrderRepo();

        public List<OrderItem> CreateOrderItem(ProductModel product, int quantity, List<OrderItem> items)
        {
            items.Add(new OrderItem(product, quantity));
            return items;
        }

        public void AddOneOrder(OrderModel order)
        {
            _repo.AddOne(order);
        }

        public List<OrderModel> GetAllOrders()
        {
            return _repo.GetAll();
        }

        public OrderModel GetOrder(string Name)
        {
            return _repo.GetAll().Find(o => o.Customer.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));
        }
    
}
}
