using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Product
{
    internal class ProductRepo
    {
        private readonly string _filePath = "F:\\Semseter2\\OOPS LAB\\ShopMangageMent\\ShopMangageMent\\Product\\products.txt";

        public ProductRepo()
        { }

        public void AddOne(ProductModel product)
        {
            using (StreamWriter sw = new StreamWriter(_filePath, true))
            {
                sw.WriteLine(product.ToString());
                Console.WriteLine();
            }
        }

        public void AddAll(List<ProductModel> products)
        {
            using (StreamWriter sw = new StreamWriter(_filePath, false))
            {
                foreach (var product in products)
                {
                    sw.WriteLine(product.ToString());
                    Console.WriteLine();
                }
            }
        }

        public List<ProductModel> GetAll()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (StreamReader sr = new StreamReader(_filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    products.Add(new ProductModel(data[0], float.Parse(data[1]), float.Parse(data[2]), float.Parse(data[3])));
                }
            }
            return products;
        }
    }
}
