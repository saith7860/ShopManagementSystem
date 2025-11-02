using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Customer
{
    internal class CustomerModel
    {
        
        public string Name;
        public int Age;
        public string Address;
        public string PhoneNumber;

        public CustomerModel(string Name, int Age, string Address, string PhoneNumber)
        {
            this.Name = Name;
            this.Age = Age;

            this.Address = Address;
            this.PhoneNumber = PhoneNumber;
        }

        public CustomerModel(CustomerModel customer)
        {
            Name = customer.Name;
            Age = customer.Age;
            PhoneNumber = customer.PhoneNumber;
            Address = customer.Address;
        }

        public override string ToString()
        {
            return $"{Name},{Age},{PhoneNumber},{Address}";
        }
    
}
}
