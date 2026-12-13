using System;

namespace GadgetStock
{
    public sealed class Category : BaseEntity
    {
        private string _name;

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category name cannot be empty.");
                _name = value.Trim();
            }
        }

        public Category(string name) : this(0, name) { }

        public Category(int id, string name) : base(id)
        {
            Name = name;
        }

        public override string GetInfo()
        {
            return "Category: " + Name;
        }
    }
}