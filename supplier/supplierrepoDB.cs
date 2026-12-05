using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ClassStore
{
    internal class SupplierRepoDB
    {
        public bool Create(SupplierModel supplier)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "INSERT INTO Supplier (Name, Phone, Company) VALUES (@Name, @Phone, @Company)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", supplier.GetName());
                cmd.Parameters.AddWithValue("@Phone", supplier.GetPhone());
                cmd.Parameters.AddWithValue("@Company", supplier.GetCompany());
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(SupplierModel supplier, string oldName)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "UPDATE Supplier SET Name=@Name, Phone=@Phone, Company=@Company WHERE Name=@OldName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", supplier.GetName());
                cmd.Parameters.AddWithValue("@Phone", supplier.GetPhone());
                cmd.Parameters.AddWithValue("@Company", supplier.GetCompany());
                cmd.Parameters.AddWithValue("@OldName", oldName);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "DELETE FROM Supplier WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<SupplierModel> GetAll()
        {
            List<SupplierModel> suppliers = new List<SupplierModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Phone, Company FROM Supplier";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    suppliers.Add(new SupplierModel(reader["Name"].ToString(), reader["Phone"].ToString(), reader["Company"].ToString()));
                reader.Close();
            }
            return suppliers;
        }

        public SupplierModel GetByName(string name)
        {
            SupplierModel supplier = null;
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Phone, Company FROM Supplier WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    supplier = new SupplierModel(reader["Name"].ToString(), reader["Phone"].ToString(), reader["Company"].ToString());
                reader.Close();
            }
            return supplier;
        }
    }
}
