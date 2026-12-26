using System;

namespace GadgetStock
{
    // Customer ক্লাস User থেকে ইনহেরিট করেছে
    public sealed class Customer : User
    {
        public Customer(int id, string fullName, string username, string password,
                        string email, string phone, DateTime dob, string gender, string address)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
        }

        // Customer কোনো অনুমতি ওভাররাইড করে না,
        // তাই বাবা-ক্লাসের ডিফল্ট (সব false) থাকে, মানে সে শুধু প্রোডাক্ট দেখতে পারবে
        public override string GetRole()
        {
            return "Customer";
        }
    }
}