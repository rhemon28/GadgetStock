using System;

namespace GadgetStock
{
    public sealed class Supplier : BaseEntity
    {
        private string _name;
        private string _phone;

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Supplier name cannot be empty.");
                _name = value.Trim();
            }
        }

        // ফাঁকা হতে পারে, তাই null হলে খালি স্ট্রিং রাখা হচ্ছে
        public string Phone
        {
            get { return _phone; }
            set { _phone = (value ?? "").Trim(); }
        }

        // Constructor overloading + chaining
        public Supplier(string name, string phone) : this(0, name, phone) { }

        public Supplier(int id, string name, string phone) : base(id)
        {
            Name = name;
            Phone = phone;
        }

        public override string GetInfo()
        {
            return "Supplier: " + Name + " (" + Phone + ")";
        }
    }
}