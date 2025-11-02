using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Customer
{
    internal class CustomerUI
    {
        private CustomerService _service;

        public CustomerUI()
        {
            _service = new CustomerService();
        }

        public void CustomerDriver()
        {
            while (true)
            {
                Console.Clear();
                int choice = CustomerMenu();

                if (choice == 1)
                    AddCustomerInput();
                else if (choice == 2)
                    UpdateCustomerInput();
                else if (choice == 3)
                    DeleteCustomerInput();
                else if (choice == 4)
                    ViewAllCustomers();
                else if (choice == 5)
                    break;
                else if (choice == 6)
                {


                    int choiceForSearch = AdvancedSearchForCustomer();
                    if (choiceForSearch == 1)
                    {
                        Console.WriteLine("Enter the name of the customer");
                        string name = Console.ReadLine();
                        CustomerModel customer = _service.SearchByName(name);
                        if (customer != null)
                        {
                            Console.WriteLine(customer.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                        }
                    }
                    else if (choiceForSearch == 2)
                    {
                        Console.WriteLine("Enter the first character of the customer");
                        char ch = char.Parse(Console.ReadLine());
                        CustomerModel customer = _service.SearchByFirstChar(ch);
                        if (customer != null)
                        {
                            Console.WriteLine(customer.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                            Console.ReadKey();
                        }
                    }
                    else if (choiceForSearch == 3)
                    {
                        Console.WriteLine("Enter the phone number of the customer");
                        string phoneNumber = Console.ReadLine();
                        CustomerModel customer = _service.SearchByPhone(phoneNumber);
                        if (customer != null)
                        {
                            Console.WriteLine(customer.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                            Console.ReadKey();
                        }
                    }
                    else if (choiceForSearch == 4)
                    {
                        Console.WriteLine("Enter the address of the customer");
                        string address = Console.ReadLine();
                        CustomerModel customer = _service.SearchByPhone(address);
                        if (customer != null)
                        {
                            Console.WriteLine(customer.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                            Console.ReadKey();
                        }
                    }
                    else if (choiceForSearch == 5)
                    {
                        Console.WriteLine("Enter the age of the customer");
                        int age = int.Parse(Console.ReadLine());
                        CustomerModel customer = _service.SearchByAge(age);
                        if (customer != null)
                        {
                            Console.WriteLine(customer.ToString());
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No found match");
                            Console.ReadKey();
                        }
                    }
                    else if (choiceForSearch == 6)
                    {
                        CustomerMenu();
                    }
                    else
                    {

                    }
                }

            }


        }

        // SIMPLE CUSTOMER MENU
        public int CustomerMenu()
        {
            Console.WriteLine("===== CUSTOMER MANAGEMENT =====");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Update Customer");
            Console.WriteLine("3. Delete Customer");
            Console.WriteLine("4. View All Customers");
            Console.WriteLine("5. Exit");
            Console.WriteLine("6.Advanced Search");
            Console.Write("Enter your choice: ");
            return int.Parse(Console.ReadLine());
        }
        public int AdvancedSearchForCustomer()
        {
            Console.WriteLine("1.Find Customer by name");
            Console.WriteLine("2.Find Customer by first character");
            Console.WriteLine("3.Find Customer by phone number");
            Console.WriteLine("4.Find Customer by address");
            Console.WriteLine("5.Find Customer by age");
            Console.WriteLine("6.Back to customer menu");

            int option = int.Parse(Console.ReadLine());
            return option;
        }
        public CustomerModel FindCustomerInput()
        {
            Console.WriteLine("Enter Customer Name: ");
            string name = Console.ReadLine();
            return _service.GetCustomer(name);
        }

        // ADD CUSTOMER
        public void AddCustomerInput()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("=== ADD CUSTOMER ===");

                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Customer Age: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Enter Customer Phone Number: ");
                string phone = Console.ReadLine();

                Console.Write("Enter Customer Address: ");
                string address = Console.ReadLine();

                CustomerModel customer = new CustomerModel(name, age, phone, address);
                _service.AddCustomer(customer);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Customer added successfully!");
                Console.ResetColor();

                Console.Write("Do you want to add another customer (y/n)? ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            } while (true);
        }

        // UPDATE CUSTOMER
        public void UpdateCustomerInput()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("=== UPDATE CUSTOMER ===");

                Console.Write("Enter Customer Name to Update: ");
                string name = Console.ReadLine();

                Console.Write("Enter New Age: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Enter New Phone Number: ");
                string phone = Console.ReadLine();

                Console.Write("Enter New Address: ");
                string address = Console.ReadLine();

                bool updated = _service.UpdateCustomer(name, age, phone, address);

                if (updated)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Customer updated successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Customer not found, cannot update.");
                }
                Console.ResetColor();

                Console.Write("Do you want to update another customer (y/n)? ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            } while (true);
        }

        // DELETE CUSTOMER
        public void DeleteCustomerInput()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("=== DELETE CUSTOMER ===");

                Console.Write("Enter Customer Name to Delete: ");
                string name = Console.ReadLine();

                bool deleted = _service.DeleteCustomer(name);

                if (deleted)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Customer deleted successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Customer not found, cannot delete.");
                }
                Console.ResetColor();

                Console.Write("Do you want to delete another customer (y/n)? ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            } while (true);
        }

        // VIEW ALL CUSTOMERS
        public void ViewAllCustomers()
        {
            Console.Clear();
            Console.WriteLine("=== ALL CUSTOMERS ===");

            var customers = _service.GetAllCustomers();
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
                return;
            }

            foreach (var c in customers)
            {
                DisplayCusomer(c);
            }

            Console.WriteLine("---------------------------");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        // DISPLAY ONE CUSTOMER
        public void DisplayCusomer(CustomerModel customer)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Name: {customer.Name}");
            Console.WriteLine($"Age: {customer.Age}");
            Console.WriteLine($"Phone: {customer.PhoneNumber}");
            Console.WriteLine($"Address: {customer.Address}");
        }

    }
}
