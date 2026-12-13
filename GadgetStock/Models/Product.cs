using System;

namespace GadgetStock
{
    public abstract class Product : BaseEntity
    {
        private string _name;
        private decimal _price;

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Brand { get; set; }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        // বাইরে থেকে সরাসরি বদলানো যাবে না, শুধু AddStock/RemoveStock দিয়ে
        public int Quantity { get; private set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public string CategoryName { get; set; }   // গ্রিডে দেখানোর জন্য
        public string SupplierName { get; set; }   // গ্রিডে দেখানোর জন্য

        // গ্রিডে দেখাবে; আসল মান আসে সাবক্লাসের ওভাররাইড থেকে (polymorphism)
        public int WarrantyMonths
        {
            get { return GetWarrantyMonths(); }
        }

        // Constructor overloading + chaining
        protected Product(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : this(0, name, brand, price, quantity, categoryId, supplierId)
        {
        }

        protected Product(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id)
        {
            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");
            Name = name;
            Brand = brand ?? "";
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        // Abstract: প্রতিটা সাবক্লাস নিজের মতো ইমপ্লিমেন্ট করবে
        public abstract int GetWarrantyMonths();

        // Virtual: সাবক্লাস চাইলে ওভাররাইড করতে পারবে
        public virtual string GetTypeName()
        {
            return "Gadget";
        }

        public void AddStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");
            Quantity += amount;
        }

        public void RemoveStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");
            if (amount > Quantity)
                throw new InsufficientStockException(Quantity, amount);
            Quantity -= amount;
        }

        // Protected: শুধু সাবক্লাস ব্যবহার করতে পারবে
        protected string FormatPrice()
        {
            return "Tk " + Price.ToString("N0");
        }

        public override string GetInfo()
        {
            return Name + " (" + Brand + ") - " + FormatPrice();
        }
    }
}