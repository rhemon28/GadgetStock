using System;

namespace GadgetStock
{
    public sealed class Salesperson : User
    {
        public string CounterNo { get; set; }

        public Salesperson(int id, string fullName, string username, string password,
                           string email, string phone, DateTime dob, string gender, string address,
                           string counterNo)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
            CounterNo = counterNo;
        }

        public override string GetRole()
        {
            return "Salesperson";
        }

        // বাড়তি তথ্য হিসেবে কাউন্টার নম্বর
        public override string ExtraInfo
        {
            get { return CounterNo; }
        }

        // Salesperson শুধু বিক্রি করতে পারে (Stock Out)
        public override bool CanStockOut()
        {
            return true;
        }
    }
}