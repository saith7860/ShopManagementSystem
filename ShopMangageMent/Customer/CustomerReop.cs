using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Customer
{
    internal class CustomerRepo
    {
        private readonly string _filePath = "F:\\Semseter2\\OOPS LAB\\ShopMangageMent\\ShopMangageMent\\Customer\\customers.txt";

        public CustomerRepo()
        { }

        public void AddOne(CustomerModel customer)
        {
            using (StreamWriter sw = new StreamWriter(_filePath, true))
            {
                sw.WriteLine(customer.ToString());
            }
        }

        public void AddAll(List<CustomerModel> customers)
        {
            using (StreamWriter sw = new StreamWriter(_filePath, false))
            {
                foreach (var customer in customers)
                {
                    sw.WriteLine(customer.ToString());
                }
            }
        }

        public List<CustomerModel> GetAll()
        {
            List<CustomerModel> customers = new List<CustomerModel>();

            if (!File.Exists(_filePath))
                return customers;

            using (StreamReader sr = new StreamReader(_filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    customers.Add(new CustomerModel(data[0], int.Parse(data[1]), data[2], data[3]));
                }
            }

            return customers;
        }
    }
}