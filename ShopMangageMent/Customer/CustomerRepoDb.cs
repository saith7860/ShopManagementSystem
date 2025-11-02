using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ShopMangageMent.Customer
{
    internal class CustomerRepoDb
    {
        public CustomerRepoDb() { }
        private readonly string conncetion = "Server=localhost;Database=ShopManagement;Trusted_Connection=True;";
        //INSERT DATA INTO CUSTOMER TABLE
        public bool Create(CustomerModel customer)
        {
            using (SqlConnection conn = new SqlConnection(conncetion))
            {
                conn.Open();
                string query = "Insert into Customer(Name,Age,Address,PhoneNumber)" +
                        "Values(@Name,@Age,@Address,@PhoneNumber)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", customer.Name);
                cmd.Parameters.AddWithValue("@Age", customer.Age);
                cmd.Parameters.AddWithValue("@Address", customer.Address);
                cmd.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
        }
        //DELETE A ROW FROM CUSTOMER TABLE BASED ON ID
        public bool Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(conncetion))
            {
                conn.Open();
                string query = "Delete from Customer where customerId=@Id";
                SqlCommand cmd=new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }

    }
}