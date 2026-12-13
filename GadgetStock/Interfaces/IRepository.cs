using System.Collections.Generic;

namespace GadgetStock
{
    // Generic interface + constraint: T অবশ্যই BaseEntity হতে হবে
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}