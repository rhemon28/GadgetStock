using System;

namespace GadgetStock
{
    public sealed class StockOut : StockTransaction
    {
        // নতুন লেনদেন
        public StockOut(int productId, int quantity)
            : base(0, productId, quantity) { }

        // ডাটাবেস থেকে লোড করা লেনদেন (overloading)
        public StockOut(int id, int productId, int quantity, DateTime date)
            : base(id, productId, quantity)
        {
            LogDate = date;
        }

        public override StockType Type
        {
            get { return StockType.OUT; }
        }

        public override void Apply(Product product)
        {
            // স্টকের চেয়ে বেশি হলে InsufficientStockException নিজে থেকেই আসবে
            product.RemoveStock(Quantity);
        }
    }
}