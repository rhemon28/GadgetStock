using System;

namespace GadgetStock
{
    // AdminUser ক্লাস User থেকে ইনহেরিট করেছে
    public sealed class AdminUser : User
    {
        public AdminUser(int id, string fullName, string username, string password,
                         string email, string phone, DateTime dob, string gender, string address)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
        }

        public override string GetRole()
        {
            return "Admin";
        }

        // Admin সবকিছু করতে পারে, তাই সব অনুমতি true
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

        public override bool CanStockIn()
        {
            return true;
        }

        public override bool CanStockOut()
        {
            return true;
        }

        public override bool CanViewStockHistory()
        {
            return true;
        }

        public override bool CanRegisterUsers()
        {
            return true;
        }
    }
}