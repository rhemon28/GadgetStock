using System.Collections.Generic;

namespace GadgetStock
{
    // StockRepository যে মেথডগুলো দিতে বাধ্য
    public interface IStockRepository
    {
        List<StockTransaction> GetAll();
        StockTransaction GetById(int id);
        void Add(StockTransaction transaction);
        void Update(StockTransaction transaction);
        void Delete(int id);
    }
}