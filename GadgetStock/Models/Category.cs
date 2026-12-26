using System;

namespace GadgetStock
{
    // Category ক্লাস BaseEntity থেকে ইনহেরিট করেছে (inheritance)
    public sealed class Category : BaseEntity
    {
        private string _name;

        // নাম খালি হলে ভুল ধরবে
        public string Name
        {
            get { return _name; }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Category name cannot be empty.");
                }
                _name = value.Trim();
            }
        }

        // constructor ১: id ছাড়া (নতুন ক্যাটাগরির জন্য)
        public Category(string name)
        {
            Name = name;
        }

        // constructor ২: id সহ (ডাটাবেস থেকে আনা ক্যাটাগরির জন্য)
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