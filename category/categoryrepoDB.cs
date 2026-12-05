using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ClassStore
{
    internal class CategoryRepoDB
    {
        public bool Create(CategoryModel category)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "INSERT INTO Category (Name, Description) VALUES (@Name, @Description)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", category.GetName());
                cmd.Parameters.AddWithValue("@Description", category.GetDescription());
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(CategoryModel category, string oldName)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "UPDATE Category SET Name=@Name, Description=@Description WHERE Name=@OldName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", category.GetName());
                cmd.Parameters.AddWithValue("@Description", category.GetDescription());
                cmd.Parameters.AddWithValue("@OldName", oldName);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "DELETE FROM Category WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<CategoryModel> GetAll()
        {
            List<CategoryModel> categories = new List<CategoryModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Description FROM Category";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string description = reader["Description"].ToString();
                    categories.Add(new CategoryModel(name, description));
                }
                reader.Close();
            }
            return categories;
        }

        public CategoryModel GetByName(string name)
        {
            CategoryModel category = null;
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Description FROM Category WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    category = new CategoryModel(reader["Name"].ToString(), reader["Description"].ToString());
                reader.Close();
            }
            return category;
        }
    }
}
