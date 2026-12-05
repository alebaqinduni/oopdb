using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ClassStore
{
    internal class ProductRepoDB
    {
        public bool Create(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "INSERT INTO Product (Name, Description, PurchasePrice, SalePrice, Discount) VALUES (@Name, @Description, @PurchasePrice, @SalePrice, @Discount)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", product.GetName());
                cmd.Parameters.AddWithValue("@Description", product.GetDescription());
                cmd.Parameters.AddWithValue("@PurchasePrice", product.GetPurchasePrice());
                cmd.Parameters.AddWithValue("@SalePrice", product.salePrice);
                cmd.Parameters.AddWithValue("@Discount", product.GetDiscount());
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(ProductModel product, string oldName)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "UPDATE Product SET Name=@Name, Description=@Description, PurchasePrice=@PurchasePrice, SalePrice=@SalePrice, Discount=@Discount WHERE Name=@OldName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", product.GetName());
                cmd.Parameters.AddWithValue("@Description", product.GetDescription());
                cmd.Parameters.AddWithValue("@PurchasePrice", product.GetPurchasePrice());
                cmd.Parameters.AddWithValue("@SalePrice", product.salePrice);
                cmd.Parameters.AddWithValue("@Discount", product.GetDiscount());
                cmd.Parameters.AddWithValue("@OldName", oldName);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "DELETE FROM Product WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<ProductModel> GetAll()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Description, PurchasePrice, SalePrice, Discount FROM Product";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new ProductModel(reader["Name"].ToString(), reader["Description"].ToString(),
                        Convert.ToSingle(reader["PurchasePrice"]), Convert.ToSingle(reader["SalePrice"]), Convert.ToSingle(reader["Discount"])));
                }
                reader.Close();
            }
            return products;
        }

        public ProductModel GetByName(string name)
        {
            ProductModel product = null;
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnectionString))
            {
                string query = "SELECT Name, Description, PurchasePrice, SalePrice, Discount FROM Product WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    product = new ProductModel(reader["Name"].ToString(), reader["Description"].ToString(),
                        Convert.ToSingle(reader["PurchasePrice"]), Convert.ToSingle(reader["SalePrice"]), Convert.ToSingle(reader["Discount"]));
                reader.Close();
            }
            return product;
        }
    }
}
