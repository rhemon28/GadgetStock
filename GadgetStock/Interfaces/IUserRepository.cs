using System.Collections.Generic;

namespace GadgetStock
{
    public interface IUserRepository
    {
        User[] GetAll();
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}