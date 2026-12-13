using System;

namespace GadgetStock
{
    public sealed class StockIn : StockTransaction
    {
        // নতুন লেনদেন
        public StockIn(int productId, int quantity)
            : base(0, productId, quantity) { }

        // ডাটাবেস থেকে লোড করা লেনদেন (overloading)
        public StockIn(int id, int productId, int quantity, DateTime date)
            : base(id, productId, quantity)
        {
            LogDate = date;
        }

        public override StockType Type
        {
            get { return StockType.IN; }
        }

        public override void Apply(Product product)
        {
            product.AddStock(Quantity);
        }
    }
}