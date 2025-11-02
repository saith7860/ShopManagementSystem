using ShopMangageMent.Customer;
using ShopMangageMent.Product;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Order
{
    internal class OrderRepo
    {
        private readonly string filePath = "F:\\Semseter2\\OOPS LAB\\ShopMangageMent\\ShopMangageMent\\Order\\orders.txt";

        public void AddOne(OrderModel order)
        {
            if (!File.Exists(filePath))
            {
                return;
            }
            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                sw.WriteLine($"{order.Customer.ToString()},{order.items.Count}");
                foreach (var item in order.items)
                {
                    sw.WriteLine($"{item.Product.ToString()},{item.Quantity},{item.TotalPrice}");
                }
            }
        }

        public void AddAll(List<OrderModel> orders)
        {
            if (!File.Exists(filePath))
            {
                return;
            }
            using (StreamWriter sw = new StreamWriter(filePath, false))
            {
                foreach (var order in orders)
                {
                    sw.WriteLine($"{order.Customer.ToString()},{order.items.Count}");
                    foreach (var item in order.items)
                    {
                        sw.WriteLine($"{item.Product.ToString()}");
                    }
                }
            }
        }

        public List<OrderModel> GetAll()
        {
            List<OrderModel> orders = new List<OrderModel>();
            if (!File.Exists(filePath))
            {
                return orders;
            }
            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                List<OrderItem> items = new List<OrderItem>();
                while ((line = sr.ReadLine()) != null)
                {
                    string[] Customer = line.Split(',');
                    CustomerModel customer = new CustomerModel(Customer[0], int.Parse(Customer[1]), Customer[2], Customer[3]);
                    for (int i = 0; i < int.Parse(Customer[4]); i++)
                    {
                        line = sr.ReadLine();
                        string[] Product = line.Split(',');
                        ProductModel product = new ProductModel(Product[0], float.Parse(Product[1]), float.Parse(Product[2]), float.Parse(Product[3]));
                        items.Add(new OrderItem(product, int.Parse(Product[4])));
                        orders.Add(new OrderModel(customer, items));
                    }
                }
            }
            return orders;
        }
    }
}

