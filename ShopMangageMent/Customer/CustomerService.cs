using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Customer
{
    internal class CustomerService
    {
        private CustomerRepo _repo;
        private CustomerRepoDb _db;
        public CustomerService()
        {
            _repo = new CustomerRepo();
        }

        public void AddCustomer(CustomerModel customer)
        {
            _db.Create(customer);
        }

        public CustomerModel GetCustomer(string name)
        {
            return _repo.GetAll().Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public bool UpdateCustomer(string name, int Age, string Phonenumber, string Address)
        {
            List<CustomerModel> customers = _repo.GetAll();
            var existingCustomer = customers.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (existingCustomer != null)
            {
                existingCustomer.Age = Age;
                existingCustomer.PhoneNumber = Phonenumber;
                existingCustomer.Address = Address;
                _repo.AddAll(customers);
                return true;
            }

            return false;
        }

        public bool DeleteCustomer(string name)
        {
            List<CustomerModel> customers = _repo.GetAll();
            var customer = customers.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (customer != null)
            {
                customers.Remove(customer);
                _repo.AddAll(customers);
                return true;
            }

            return false;
        }

        public List<CustomerModel> GetAllCustomers()
        {
            return _repo.GetAll();
        }
        public CustomerModel SearchByName(string name)
        {
            //List<CustomerModel> customerByName = new List<CustomerModel>();
            List<CustomerModel> customerModels = _repo.GetAll();

            foreach (var customer in customerModels)
            {
                if (customer.Name.ToLower() == name.ToLower())
                {
                    return customer;
                }


            }
            return null;
        }

        public CustomerModel SearchByPhone(string phoneNumber)
        {

            List<CustomerModel> customerModels = _repo.GetAll();

            foreach (var customer in customerModels)
            {

                if (customer.PhoneNumber == phoneNumber)
                {
                    return customer;
                }

            }
            return null;
        }
        public CustomerModel SearchByAddress(string address)
        {

            List<CustomerModel> customerModels = _repo.GetAll();

            foreach (var customer in customerModels)
            {
                if (customer.Address.ToLower() == address.ToLower())
                {
                    return customer;
                }

            }
            return null;
        }
        public CustomerModel SearchByAge(int age)
        {

            List<CustomerModel> customerModels = _repo.GetAll();

            foreach (var customer in customerModels)
            {
                if (customer.Age == age)
                {
                    return customer;
                }

            }


            return null;
        }
        public CustomerModel SearchByFirstChar(char letter)
        {

            List<CustomerModel> customerModels = _repo.GetAll();

            foreach (var customer in customerModels)
            {
                if (customer.Name[0] == letter)
                {
                    return customer;
                }

            }


            return null;
        }
    }
}
