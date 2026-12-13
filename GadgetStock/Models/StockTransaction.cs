using System;

namespace GadgetStock
{
    public abstract class StockTransaction : BaseEntity
    {
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime LogDate { get; protected set; }
        public string ProductName { get; set; }   // হিস্ট্রি গ্রিডে দেখানোর জন্য

        // Abstract property ও method: সাবক্লাস নিজের মতো বানাবে
        public abstract StockType Type { get; }
        public abstract void Apply(Product product);

        protected StockTransaction(int id, int productId, int quantity)
            : base(id)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            ProductId = productId;
            Quantity = quantity;
            LogDate = DateTime.Now;
        }

        public override string GetInfo()
        {
            return Type + " " + Quantity + " unit(s) of product #" + ProductId;
        }
    }
}