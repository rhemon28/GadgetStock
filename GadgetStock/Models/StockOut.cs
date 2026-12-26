using System;

namespace GadgetStock
{
    // StockOut: মাল বের করা (বিক্রি)
    public sealed class StockOut : StockTransaction
    {
        // নতুন লেনদেন
        public StockOut(int productId, int quantity)
            : base(0, productId, quantity, StockType.OUT)
        {
        }

        // ডাটাবেস থেকে আনা লেনদেন
        public StockOut(int id, int productId, int quantity, DateTime date)
            : base(id, productId, quantity, StockType.OUT, date)
        {
        }

        // প্রোডাক্টের স্টক কমানো
        // স্টকের চেয়ে বেশি হলে RemoveStock() নিজেই InsufficientStockException ছুঁড়বে
        public override void Apply(Product product)
        {
            product.RemoveStock(Quantity);
        }
    }
}