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
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Supplier name cannot be empty.");
                }
                _name = value.Trim();
            }
        }

        // ফোন ফাঁকা হতে পারে, null এলে খালি লেখা রাখা হবে
        public string Phone
        {
            get { return _phone; }
            set
            {
                if (value == null)
                {
                    _phone = "";
                }
                else
                {
                    _phone = value.Trim();
                }
            }
        }

        // constructor ১: id ছাড়া (নতুন সাপ্লায়ার)
        public Supplier(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        // constructor ২: id সহ (ডাটাবেস থেকে আনা সাপ্লায়ার)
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