using System;

namespace GadgetStock
{

    public sealed class Customer : User
    {
        public Customer(int id, string fullName, string username, string password,
                        string email, string phone, DateTime dob, string gender, string address)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
        }


        public override string GetRole()
        {
            return "Customer";
        }
    }
}