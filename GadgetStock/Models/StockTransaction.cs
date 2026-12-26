using System;

namespace GadgetStock
{
    // abstract ক্লাস: StockIn আর StockOut এর কমন অংশ
    public abstract class StockTransaction : BaseEntity
    {
        private int _productId;
        private int _quantity;
        private DateTime _logDate;
        private StockType _type;

        // এই প্রপার্টিগুলো শুধু পড়া যায়, মান বসে constructor থেকে
        public int ProductId
        {
            get { return _productId; }
        }

        public int Quantity
        {
            get { return _quantity; }
        }

        public DateTime LogDate
        {
            get { return _logDate; }
        }

        // IN নাকি OUT
        public StockType Type
        {
            get { return _type; }
        }

        // হিস্ট্রি গ্রিডে প্রোডাক্টের নাম দেখানোর জন্য
        public string ProductName { get; set; }

        // abstract মেথড: StockIn স্টক বাড়ায়, StockOut কমায় (polymorphism)
        public abstract void Apply(Product product);

        // constructor ১: নতুন লেনদেন, তারিখ হবে এখনকার সময়
        protected StockTransaction(int id, int productId, int quantity, StockType type)
            : base(id)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            _productId = productId;
            _quantity = quantity;
            _type = type;
            _logDate = DateTime.Now;
        }

        // constructor ২: ডাটাবেস থেকে আনা লেনদেন, তারিখ দেওয়া থাকে
        protected StockTransaction(int id, int productId, int quantity, StockType type, DateTime logDate)
            : base(id)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            _productId = productId;
            _quantity = quantity;
            _type = type;
            _logDate = logDate;
        }

        public override string GetInfo()
        {
            return Type.ToString() + " " + Quantity + " unit(s) of product #" + ProductId;
        }
    }
}