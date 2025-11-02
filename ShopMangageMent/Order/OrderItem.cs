using ShopMangageMent.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Order
{
    internal class OrderItem
    {
        public ProductModel Product;
        public int Quantity;
        public float TotalPrice;

        public OrderItem(ProductModel product, int quantity)
        {
            Product = product;
            Quantity = quantity;
            TotalPrice = product.SalePrice * quantity;
        }
    }
}
