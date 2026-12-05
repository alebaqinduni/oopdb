
using System;
using System.Collections.Generic;
using System.IO;

namespace ClassStore
{
    internal class ProductService
    {
        private ProductRepoDB _repo = new ProductRepoDB();

        public void SaveProduct(ProductModel product)
        {
            _repo.Create(product);
            File.AppendAllText("history.txt", "Product added: " + product.GetName() + Environment.NewLine);
        }

        public List<ProductModel> GetAllProducts()
        {
            return _repo.GetAll();
        }

        public ProductModel SearchByName(string name)
        {
            return _repo.GetByName(name);
        }

        public bool DeleteProduct(string name)
        {
            bool result = _repo.Delete(name);

            if (result)
            {
                File.AppendAllText("history.txt", "Product deleted: " + name + Environment.NewLine);
            }

            return result;
        }

        public bool UpdateProductPrice(string name, float SalePrice)
        {
            ProductModel product = _repo.GetByName(name);

            if (product != null)
            {
                product.SetSalePrice(SalePrice);

                bool result = _repo.Update(product, name);

                if (result)
                {
                    File.AppendAllText("history.txt", "Product Price updated: " + name + Environment.NewLine);
                }

                return result;
            }

            return false;
        }

        public List<ProductModel> SearchByPartialName(string name)
        {
            List<ProductModel> products = _repo.GetAll();
            List<ProductModel> answer = new List<ProductModel>();

            foreach (ProductModel p in products)
            {
                if (p.GetName().ToLower().Contains(name.ToLower()))
                {
                    answer.Add(p);
                }
            }

            return answer;
        }

        public List<ProductModel> SortAscending()
        {
            List<ProductModel> products = _repo.GetAll();

            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = i + 1; j < products.Count; j++)
                {
                    string a = products[i].GetName();
                    string b = products[j].GetName();

                    if (a[0] > b[0])
                    {
                        ProductModel temp = products[i];
                        products[i] = products[j];
                        products[j] = temp;
                    }
                }
            }

            return products;
        }

        public List<ProductModel> SortDescending()
        {
            List<ProductModel> products = _repo.GetAll();

            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = i + 1; j < products.Count; j++)
                {
                    string a = products[i].GetName();
                    string b = products[j].GetName();

                    if (a[0] < b[0])
                    {
                        ProductModel temp = products[i];
                        products[i] = products[j];
                        products[j] = temp;
                    }
                }
            }

            return products;
        }
    }
}
