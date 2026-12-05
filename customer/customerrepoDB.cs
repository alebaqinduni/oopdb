using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ClassStore
{
    internal class CustomerRepoDB
    {
        public bool Create(CustomerModel customer)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "INSERT INTO Customer (Name, Phone, Email) VALUES (@Name, @Phone, @Email)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", customer.GetName());
                cmd.Parameters.AddWithValue("@Phone", customer.GetPhone());
                cmd.Parameters.AddWithValue("@Email", customer.GetEmail());
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(CustomerModel customer, string oldName)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "UPDATE Customer SET Name=@Name, Phone=@Phone, Email=@Email WHERE Name=@OldName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", customer.GetName());
                cmd.Parameters.AddWithValue("@Phone", customer.GetPhone());
                cmd.Parameters.AddWithValue("@Email", customer.GetEmail());
                cmd.Parameters.AddWithValue("@OldName", oldName);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "DELETE FROM Customer WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<CustomerModel> GetAll()
        {
            List<CustomerModel> customers = new List<CustomerModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Phone, Email FROM Customer";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string phone = reader["Phone"].ToString();
                    string email = reader["Email"].ToString();
                    customers.Add(new CustomerModel(name, phone, email));
                }
                reader.Close();
            }
            return customers;
        }

        public CustomerModel GetByName(string name)
        {
            CustomerModel customer = null;
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Phone, Email FROM Customer WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    customer = new CustomerModel(reader["Name"].ToString(), reader["Phone"].ToString(), reader["Email"].ToString());
                reader.Close();
            }
            return customer;
        }
    }
}
