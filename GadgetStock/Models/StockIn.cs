using System;

namespace GadgetStock
{
    // StockIn: মাল ঢোকানো
    public sealed class StockIn : StockTransaction
    {
        // নতুন লেনদেন
        public StockIn(int productId, int quantity)
            : base(0, productId, quantity, StockType.IN)
        {
        }

        // ডাটাবেস থেকে আনা লেনদেন
        public StockIn(int id, int productId, int quantity, DateTime date)
            : base(id, productId, quantity, StockType.IN, date)
        {
        }

        // প্রোডাক্টের স্টক বাড়ানো
        public override void Apply(Product product)
        {
            product.AddStock(Quantity);
        }
    }
}