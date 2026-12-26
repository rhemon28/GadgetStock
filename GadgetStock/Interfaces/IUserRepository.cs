using System.Collections.Generic;

namespace GadgetStock
{
    // UserRepository যে মেথডগুলো দিতে বাধ্য
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}