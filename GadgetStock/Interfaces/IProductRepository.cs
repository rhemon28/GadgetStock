using System.Collections.Generic;

namespace GadgetStock
{
    // ProductRepository যে মেথডগুলো দিতে বাধ্য
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        List<Product> Search(string keyword);
    }
}