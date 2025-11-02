using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShopMangageMent.Product
{
    internal class ProductUI
    {
        private ProductService _service;

        public ProductUI()
        {
            _service = new ProductService();
        }

        public void ProductDriver()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PRODUCT MANAGEMENT ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Update Product");
                Console.WriteLine("3. Delete Product");
                Console.WriteLine("4. View All Products");
                Console.WriteLine("5. Exit");
                Console.WriteLine("6.Advanced Search");
                Console.Write("Enter your choice (1–6): ");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    AddProductInput();
                }
                else if (choice == 2)
                {
                    UpdateProductInput();
                }
                else if (choice == 3)
                {
                    DeleteProductInput();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    var products = _service.GetAllProducts();
                    if (products.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No products found.");
                        Console.ResetColor();
                    }
                    else
                    {
                        foreach (var product in products)
                        {
                            DisplayProduct(product);
                        }
                        Console.WriteLine("----------------------------------");
                    }
                    Console.ReadKey();
                }
                else if (choice == 5)
                {
                    break;
                }
                else if (choice == 6)
                {
                    int option = AdvancedSearchForProducts();
                    if (option == 1)
                    {
                        Console.WriteLine("Enter the name of the product");
                        string name = Console.ReadLine();
                        ProductModel product = _service.ProductByName(name);
                        if (product != null)
                        {
                            Console.WriteLine(product.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                            Console.ReadKey();
                        }

                    }
                    else if (option == 2)
                    {
                        Console.WriteLine("Enter the purchase price of the product");
                        float purchasePrice = float.Parse(Console.ReadLine());
                        List<ProductModel> products = _service.ProductsByPrice(purchasePrice);
                        if (products.Count != 0)
                        {
                            foreach (var product in products)
                            {
                                Console.WriteLine(product.ToString());

                            }
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No match found.");

                            Console.ReadKey();
                        }



                    }
                    else if (option == 3)
                    {
                        Console.WriteLine("Enter the value from where you want to start searching");
                        float fromValue = float.Parse(Console.ReadLine());
                        Console.WriteLine("Enter the value from where you want to end searching");
                        float toValue = float.Parse(Console.ReadLine());

                        List<ProductModel> products = _service.ProductsByRange(fromValue, toValue);
                        if (products.Count != 0)
                        {
                            foreach (var product in products)
                            {
                                Console.WriteLine(product.ToString());

                            }
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No match found.");

                            Console.ReadKey();
                        }



                    }
                    else if (option == 4)
                    {
                        Console.WriteLine("Enter the  price of the product");
                        float price = float.Parse(Console.ReadLine());
                        List<ProductModel> products = _service.ProductByDifference(price);
                        if (products.Count != 0)
                        {
                            foreach (var product in products)
                            {
                                Console.WriteLine(product.ToString());

                            }
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No match found.");

                            Console.ReadKey();
                        }



                    }
                    else if (option == 5)
                    {
                        Console.WriteLine("Enter the  letters of the  name of the product");
                        string lettters = Console.ReadLine();
                        List<ProductModel> products = _service.ProductByLetters(lettters);

                        if (products.Count != 0)
                        {
                            foreach (var product in products)
                            {
                                Console.WriteLine(product.ToString());

                            }
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No match found.");

                            Console.ReadKey();
                        }

                    }

                    else
                    {
                        Console.WriteLine("Enter the correct option");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice. Try again.");
                    Console.ResetColor();
                    Thread.Sleep(800);
                }
            }
        }

        public ProductModel GetProductInput()
        {
            Console.WriteLine("Enter Product Name: ");
            string name = Console.ReadLine();
            return _service.GetProduct(name);
        }
        //------------------Advanced Search Menu------------
        public int AdvancedSearchForProducts()
        {
            Console.WriteLine("1.Search Product by name");
            Console.WriteLine("2.Search All Products by Price");
            Console.WriteLine("3.Find Products Between a Given Price Range");
            Console.WriteLine("4.Find Products by Price Difference");
            Console.WriteLine("5.Find Products by Substring");


            int option = int.Parse(Console.ReadLine());
            return option;
        }
        // ------------------ ADD PRODUCT ------------------
        public void AddProductInput()
        {
        ReAdd:
            Console.Clear();
            Console.WriteLine("=== ADD PRODUCT ===");

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Purchase Price: ");
            float purchasePrice = float.Parse(Console.ReadLine());

            Console.Write("Enter Sale Price: ");
            float salePrice = float.Parse(Console.ReadLine());

            Console.Write("Enter Discount: ");
            float discount = float.Parse(Console.ReadLine());

            ProductModel product = new ProductModel(name, purchasePrice, salePrice, discount);
            _service.AddProduct(product);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Product added successfully!");
            Console.ResetColor();

            Console.Write("Add another product? (y/n): ");
            string again = Console.ReadLine().ToLower();
            if (again == "y")
            {
                goto ReAdd;
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        // ------------------ UPDATE PRODUCT ------------------
        public void UpdateProductInput()
        {
        ReUpdate:
            Console.Clear();
            Console.WriteLine("=== UPDATE PRODUCT ===");

            Console.Write("Enter Product Name to Update: ");
            string name = Console.ReadLine();

            Console.Write("Enter New Purchase Price: ");
            float purchasePrice = float.Parse(Console.ReadLine());

            Console.Write("Enter New Sale Price: ");
            float salePrice = float.Parse(Console.ReadLine());

            Console.Write("Enter New Discount: ");
            float discount = float.Parse(Console.ReadLine());

            bool result = _service.UpdateProduct(name, purchasePrice, salePrice, discount);

            if (!result)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product not found. Cannot update.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Product updated successfully!");
                Console.ResetColor();
            }

            Console.Write("Update another product? (y/n): ");
            string again = Console.ReadLine().ToLower();
            if (again == "y")
            {
                goto ReUpdate;
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        // ------------------ DELETE PRODUCT ------------------
        public void DeleteProductInput()
        {
        ReDelete:
            Console.Clear();
            Console.WriteLine("=== DELETE PRODUCT ===");

            Console.Write("Enter Product Name to Delete: ");
            string name = Console.ReadLine();
            bool result = _service.DeleteProduct(name);

            if (!result)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product not found. Cannot delete.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Product deleted successfully!");
                Console.ResetColor();
            }

            Console.Write("Delete another product? (y/n): ");
            string again = Console.ReadLine().ToLower();
            if (again == "y")
            {
                goto ReDelete;
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        public void DisplayProduct(ProductModel product)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Product Name: {product.Name}");
            Console.WriteLine($"Product Purchase Price: {product.PurchasePrice}");
            Console.WriteLine($"Product Sale Price: {product.SalePrice}");
            Console.WriteLine($"Product Discount: {product.Discount}");
        }
    }
}
