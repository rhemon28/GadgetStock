using System;

namespace GadgetStock
{
    // সব মডেলের সাধারণ বাবা-ক্লাস (abstract মানে সরাসরি new BaseEntity() করা যায় না)
    public abstract class BaseEntity
    {
        // private ফিল্ড: বাইরে থেকে সরাসরি ছোঁয়া যায় না
        private int _id;

        // Id প্রপার্টি: ঋণাত্মক সংখ্যা দিলে ভুল ধরবে
        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Id cannot be negative.");
                }
                _id = value;
            }
        }

        // id ছাড়া constructor
        protected BaseEntity()
        {
            _id = 0;
        }

        protected BaseEntity(int id)
        {
            Id = id;
        }

        // abstract মেথড: প্রতিটা সাবক্লাসকে নিজের মতো করে লিখতেই হবে
        public abstract string GetInfo();

        // ToString() কে override করা হয়েছে
        public override string ToString()
        {
            return GetInfo();
        }
    }
}