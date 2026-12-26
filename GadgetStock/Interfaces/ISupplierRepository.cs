using System.Collections.Generic;

namespace GadgetStock
{
    // SupplierRepository যে মেথডগুলো দিতে বাধ্য
    public interface ISupplierRepository
    {
        List<Supplier> GetAll();
        Supplier GetById(int id);
        void Add(Supplier supplier);
        void Update(Supplier supplier);
        void Delete(int id);
        List<Supplier> Search(string keyword);
    }
}