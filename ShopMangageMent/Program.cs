using ShopMangageMent.Customer;
using ShopMangageMent.Order;
using ShopMangageMent.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                int choice = MainMenu();
                if (choice == 1)
                {
                    Console.Clear();
                    ProductUI productUI = new ProductUI();
                    productUI.ProductDriver();
                    Console.ReadKey();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    CustomerUI customerUI = new CustomerUI();
                    customerUI.CustomerDriver();
                    customerUI.CustomerDriver();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    OrderUI orderUI = new OrderUI();
                    orderUI.AddOrderInput();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    OrderUI orderUI = new OrderUI();
                    orderUI.OrderDriver(orderUI.ViewOrderMenu());
                }
                else if (choice == 5)
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Enter the right choice from the given options");
                }
            }
        }

        private static int MainMenu()
        {
            Console.WriteLine("=== MAIN MENU ===");
            Console.WriteLine("1. Product Management");
            Console.WriteLine("2. Customer Management");
            Console.WriteLine("3. Order Management");
            Console.WriteLine("4. View Order History");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");
            return int.Parse(Console.ReadLine());
        }
    }
    }

