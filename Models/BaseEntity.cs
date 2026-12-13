using System;

namespace GadgetStock
{
    // Abstract class: সব মডেলের কমন বেস
    public abstract class BaseEntity
    {
        private int _id;   // Encapsulation: private ফিল্ড

        // Property + validation
        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Id cannot be negative.");
                _id = value;
            }
        }

        protected BaseEntity() { }                    // default constructor

        protected BaseEntity(int id)                  // parameterized constructor
        {
            Id = id;
        }

        // Abstract method: সাবক্লাসকে ইমপ্লিমেন্ট করতেই হবে
        public abstract string GetInfo();

        // Overriding: object-এর ToString
        public override string ToString()
        {
            return GetInfo();
        }
    }
}