using System;

namespace GadgetStock
{
    // sealed: এই ক্লাস থেকে আর কেউ ইনহেরিট করতে পারবে না
    public sealed class StoreManager : User
    {
        public string Branch { get; set; }

        public StoreManager(int id, string fullName, string username, string password,
                            string email, string phone, DateTime dob, string gender, string address,
                            string branch)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
            Branch = branch;
        }

        public override string GetRole()
        {
            return "Store Manager";
        }

        // বাড়তি তথ্য হিসেবে শাখার নাম
        public override string ExtraInfo
        {
            get { return Branch; }
        }

        // Manager: ক্যাটাগরি, সাপ্লায়ার, প্রোডাক্ট ম্যানেজ করতে পারে আর স্টকের হিস্ট্রি দেখতে পারে
        public override bool CanManageCategories()
        {
            return true;
        }

        public override bool CanManageSuppliers()
        {
            return true;
        }

        public override bool CanManageProducts()
        {
            return true;
        }

        public override bool CanViewStockHistory()
        {
            return true;
        }
    }
}