using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Product
{
    internal class ProductModel
    {
        public string Name;
        public float PurchasePrice;
        public float SalePrice;
        public float Discount;

        public ProductModel(string name, float purchasePrice, float salePrice, float discount)
        {
            Name = name;
            PurchasePrice = purchasePrice;
            SalePrice = salePrice;
            Discount = discount;
        }

        public ProductModel(ProductModel product)
        {
            Name = product.Name;
            PurchasePrice = product.PurchasePrice;
            SalePrice = product.SalePrice;
            Discount = product.Discount;
        }

        public override string ToString()
        {
            return $"{Name},{PurchasePrice},{SalePrice},{Discount}";
        }
    }
}
