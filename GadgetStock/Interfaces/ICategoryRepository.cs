using System.Collections.Generic;

namespace GadgetStock
{
    // CategoryRepository যে মেথডগুলো দিতে বাধ্য
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
        List<Category> Search(string keyword);
    }
}