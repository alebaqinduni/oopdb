
using System;
using System.Collections.Generic;
using System.IO;

namespace ClassStore
{
    internal class SupplierService
    {
        private SupplierRepoDB _repo = new SupplierRepoDB();

        public void SaveSupplier(SupplierModel item)
        {
            _repo.Create(item);
            File.AppendAllText("history.txt", "Supplier added: " + item.GetName() + Environment.NewLine);
        }

        public List<SupplierModel> GetAllSuppliers()
        {
            return _repo.GetAll();
        }

        public List<SupplierModel> SearchByPartialName(string name)
        {
            List<SupplierModel> products = _repo.GetAll();
            List<SupplierModel> answer = new List<SupplierModel>();

            foreach (SupplierModel p in products)
            {
                if (p.GetName().ToLower().Contains(name.ToLower()))
                {
                    answer.Add(p);
                }
            }

            return answer;
        }

        public SupplierModel SearchByName(string name)
        {
            return _repo.GetByName(name);
        }

        public bool DeleteSupplier(string name)
        {
            bool result = _repo.Delete(name);

            if (result)
            {
                File.AppendAllText("history.txt", "Supplier deleted: " + name + Environment.NewLine);
            }

            return result;
        }

        public bool UpdateSupplier(string oldname, string name, string phone, string company)
        {
            SupplierModel item = new SupplierModel(name, phone, company);

            bool result = _repo.Update(item, oldname);

            if (result)
            {
                File.AppendAllText("history.txt", "Supplier updated: " + name + Environment.NewLine);
            }

            return result;
        }
    }
}
