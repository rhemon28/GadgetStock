using System;

namespace GadgetStock
{
    // Product একটা abstract ক্লাস: সরাসরি new Product() করা যাবে না,
    // MobilePhone, Headphone ইত্যাদি সাবক্লাস বানাতে হবে
    public abstract class Product : BaseEntity
    {
        private string _name;
        private decimal _price;
        private int _quantity;

        public string Name
        {
            get { return _name; }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Product name cannot be empty.");
                }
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
                {
                    throw new ArgumentException("Price cannot be negative.");
                }
                _price = value;
            }
        }

        // Quantity শুধু পড়া যায়, সরাসরি বদলানো যায় না।
        // বদলাতে হলে AddStock() বা RemoveStock() ব্যবহার করতে হবে
        public int Quantity
        {
            get { return _quantity; }
        }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        // গ্রিডে নাম দেখানোর জন্য
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }

        // গ্রিডে ওয়ারেন্টি দেখানোর জন্য।
        // আসল মান আসে সাবক্লাসের GetWarrantyMonths() থেকে (polymorphism)
        public int WarrantyMonths
        {
            get { return GetWarrantyMonths(); }
        }

        // constructor ১: id ছাড়া (নতুন প্রোডাক্ট)
        protected Product(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
        {
            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }
            Name = name;
            if (brand == null)
            {
                Brand = "";
            }
            else
            {
                Brand = brand;
            }
            Price = price;
            _quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        // constructor ২: id সহ (ডাটাবেস থেকে আনা প্রোডাক্ট)
        protected Product(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id)
        {
            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }
            Name = name;
            if (brand == null)
            {
                Brand = "";
            }
            else
            {
                Brand = brand;
            }
            Price = price;
            _quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        // abstract মেথড: প্রতিটা সাবক্লাস নিজের ওয়ারেন্টি লিখবে
        public abstract int GetWarrantyMonths();

        // virtual মেথড: সাবক্লাস চাইলে বদলে (override করে) নিতে পারে
        public virtual string GetTypeName()
        {
            return "Gadget";
        }

        // স্টক বাড়ানো
        public void AddStock(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            _quantity = _quantity + amount;
        }

        // স্টক কমানো (স্টকের চেয়ে বেশি চাইলে নিজের তৈরি exception ছুঁড়বে)
        public void RemoveStock(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            if (amount > _quantity)
            {
                throw new InsufficientStockException(_quantity, amount);
            }
            _quantity = _quantity - amount;
        }

        // protected মেথড: শুধু Product আর তার সাবক্লাস ব্যবহার করতে পারবে, বাইরে থেকে নয়
        protected string FormatPrice()
        {
            return "Tk " + Price;
        }

        public override string GetInfo()
        {
            return Name + " (" + Brand + ") - " + FormatPrice();
        }
    }
}