
using System;
using System.Collections.Generic;
using System.IO;

namespace ClassStore
{
    internal class CategoryService
    {
        private CategoryRepoDB _repo = new CategoryRepoDB();

        public void SaveCategory(CategoryModel item)
        {
            _repo.Create(item);
            File.AppendAllText("history.txt", "Category added: " + item.GetName() + Environment.NewLine);
        }

        public List<CategoryModel> GetAllCategorys()
        {
            return _repo.GetAll();
        }

        public List<CategoryModel> SearchByPartialName(string name)
        {
            List<CategoryModel> products = _repo.GetAll();
            List<CategoryModel> answer = new List<CategoryModel>();

            foreach (CategoryModel p in products)
            {
                if (p.GetName().ToLower().Contains(name.ToLower()))
                {
                    answer.Add(p);
                }
            }
            return answer;
        }

        public CategoryModel SearchByName(string name)
        {
            return _repo.GetByName(name);
        }

        public bool DeleteCategory(string name)
        {
            bool result = _repo.Delete(name);

            if (result)
            {
                File.AppendAllText("history.txt", "Category deleted: " + name + Environment.NewLine);
            }

            return result;
        }

        public bool UpdateCategory(string oldName, string name, string description)
        {
            CategoryModel item = new CategoryModel(name, description);

            bool result = _repo.Update(item, oldName);

            if (result)
            {
                File.AppendAllText("history.txt", "Category updated: " + name + Environment.NewLine);
            }

            return result;
        }
    }
}
