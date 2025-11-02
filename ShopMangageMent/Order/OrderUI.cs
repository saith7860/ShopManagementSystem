using ShopMangageMent.Customer;
using ShopMangageMent.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShopMangageMent.Order
{
    internal class OrderUI
    {
        private OrderService _service;
        private CustomerUI _customerUI = new CustomerUI();
        private ProductUI _productUI = new ProductUI();
        private CustomerService _customerService = new CustomerService();

        public OrderUI()
        {
            _service = new OrderService();
        }

        // ======= MENU FUNCTIONS =======
        public int MenuOrder()
        {
            Console.Clear();
            Console.WriteLine("=== Order Management ===");
            Console.WriteLine("1. Create New Order");
            Console.WriteLine("2. View Order History");
            Console.WriteLine("3. Return to Main Menu");
            Console.Write("Enter your choice: ");
            return int.Parse(Console.ReadLine());
        }

        public int ViewOrderMenu()
        {
            Console.Clear();
            Console.WriteLine("=== View Order History ===");
            Console.WriteLine("1. View All Orders");
            Console.WriteLine("2. View Order By Customer Name");
            Console.WriteLine("3. Return to Main Menu");
            Console.Write("Enter your choice: ");
            return int.Parse(Console.ReadLine());
        }

        // ======= DRIVER =======
        public void OrderDriver(int choice)
        {
            if (choice == 1)
            {
                var orders = _service.GetAllOrders();
                Console.Clear();
                if (orders.Count < 1)
                {
                    Console.WriteLine("No orders found.");
                    Thread.Sleep(500);
                }
                else
                {
                    foreach (var order in orders)
                    {
                        DisplayOrder(order);
                    }
                }
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
            }
            else if (choice == 2)
            {
                Console.Clear();
                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();
                var foundOrder = _service.GetOrder(name);

                if (foundOrder == null)
                {
                    Console.WriteLine("Order not found.");
                }
                else
                {
                    DisplayOrder(foundOrder);
                }

                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
            }
        }

        // ======= ADD ORDER =======
        public void AddOrderInput()
        {
            bool addAnotherOrder = true;
            var customer = _customerUI.FindCustomerInput();

            List<OrderItem> items = new List<OrderItem>();

            // Step 1: Ask for customer


            // If customer not found, ask to add new one
            if (customer == null)
            {
                Console.WriteLine("Customer not found. Please enter new customer details.");
                _customerUI.AddCustomerInput(); // Takes new customer input and save it

                Console.WriteLine("New customer added successfully!\n");
            }
            else { _customerUI.DisplayCusomer(customer); }


            // Step 2: Add products
            bool addAnotherProduct = true;
            while (addAnotherProduct)
            {
                var product = _productUI.GetProductInput();

                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    
                    addAnotherProduct = false;
                    MenuOrder();
                    
                }
                else
                {
                    _productUI.DisplayProduct(product);

                    Console.Write("Enter Product Quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    // Add product to order list
                    items = _service.CreateOrderItem(product, quantity, items);

                    Console.Write("Do you want to add another product? (y/n): ");
                    string yesOrNo = Console.ReadLine();
                    if (yesOrNo == "y")
                    {
                        addAnotherProduct = true;
                    }
                    else
                    {
                        addAnotherProduct = false;
                    }


                }
            }
            // Step 3: Save order and write to file
            var order = new OrderModel(customer, items);
            _service.AddOneOrder(order);
            //_service.SaveOrderToFile(order, "orders.txt"); // Saves readable order details

            Console.WriteLine("Order added and saved successfully.\n");

        }

        // ======= DISPLAY =======
        public void DisplayOrder(OrderModel order)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("----------------------------------");
            Console.ResetColor();

            Console.WriteLine($"Customer Name: {order.Customer.Name}");
            Console.WriteLine($"Customer Age: {order.Customer.Age}");
            Console.WriteLine($"Customer Phone Number: {order.Customer.PhoneNumber}");
            Console.WriteLine($"Customer Address: {order.Customer.Address}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("----------------------------------");
            Console.ResetColor();

            if (order.items.Count < 1)
            {
                Console.WriteLine("No items found.");
                Thread.Sleep(500);
                return;
            }

            Console.WriteLine("Items Purchased:");
            foreach (var item in order.items)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("----------------------------------");
                Console.ResetColor();
                Console.WriteLine($"Product Name: {item.Product.Name}");
                Console.WriteLine($"Product Price: {item.Product.SalePrice}");
                Console.WriteLine($"Product Purchase Price: {item.Product.PurchasePrice}");
                Console.WriteLine($"Product Discount: {item.Product.Discount}");
                Console.WriteLine($"Product Quantity: {item.Quantity}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("----------------------------------");
            Console.ResetColor();
        }
    }
}
