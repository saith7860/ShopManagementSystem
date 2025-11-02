using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Product
{
    internal class ProductService
    {
        private ProductRepo _repo;

        public ProductService()
        {
            _repo = new ProductRepo();
        }

        public void AddProduct(ProductModel product)
        {
            _repo.AddOne(product);
        }

        public ProductModel GetProduct(string name)
        {
            List<ProductModel> products = _repo.GetAll();
            var product = products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return product;
        }

        public bool UpdateProduct(string name, float purchasePrice, float salePrice, float discount)
        {
            List<ProductModel> products = _repo.GetAll();
            var product = products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product != null)
            {
                product.PurchasePrice = purchasePrice;
                product.SalePrice = salePrice;
                product.Discount = discount;
                _repo.AddAll(products);
                return true;
            }

            return false;
        }

        public bool DeleteProduct(string name)
        {
            List<ProductModel> products = _repo.GetAll();
            var product = products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product != null)
            {
                products.Remove(product);
                _repo.AddAll(products);
                return true;
            }
            return false;
        }

        public List<ProductModel> GetAllProducts()
        {
            return _repo.GetAll();
        }
        //-------------------Search product by name-----------------
        public ProductModel ProductByName(string name)
        {

            List<ProductModel> productModels = _repo.GetAll();
            foreach (var product in productModels)
            {
                if (product.Name == name)
                {
                    return product;
                }

            }
            return null;
        }
        //-----------------Search product by purchase price
        public List<ProductModel> ProductsByPrice(float PurchasePrice)
        {
            List<ProductModel> productByPrices = new List<ProductModel>();
            List<ProductModel> productModels = _repo.GetAll();
            foreach (var product in productModels)
            {
                if (product.PurchasePrice == PurchasePrice)
                {
                    productByPrices.Add(product);
                }

            }
            return productByPrices;
        }
        public List<ProductModel> ProductsByRange(float fromValue, float toValue)
        {
            List<ProductModel> productByPriceRange = new List<ProductModel>();
            List<ProductModel> productModels = _repo.GetAll();
            foreach (var product in productModels)
            {
                if (product.PurchasePrice >= fromValue && product.PurchasePrice <= toValue)
                {
                    productByPriceRange.Add(product);
                }


            }

            return productByPriceRange;

        }
        public List<ProductModel> ProductByDifference(float price)
        {
            List<ProductModel> productByPriceDifference = new List<ProductModel>();
            List<ProductModel> productModels = _repo.GetAll();
            foreach (var product in productModels)
            {
                if ((product.SalePrice - product.PurchasePrice) == price)
                {
                    productByPriceDifference.Add(product);
                }


            }
            return productByPriceDifference;
        }
        public List<ProductModel> ProductByLetters(string letters)
        {
            List<ProductModel> productsByLetters = new List<ProductModel>();
            List<ProductModel> productModels = _repo.GetAll();
            string lowerCase = letters.ToLower();

            foreach (var product in productModels)
            {
                string lowerName = product.Name.ToLower();
                if (lowerName.Contains(lowerCase))
                {
                    productsByLetters.Add(product);
                }

            }
            return productsByLetters;
        }
    }
}
