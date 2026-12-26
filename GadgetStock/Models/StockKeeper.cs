using System;

namespace GadgetStock
{
    public sealed class StockKeeper : User
    {
        public string Shift { get; set; }

        public StockKeeper(int id, string fullName, string username, string password,
                           string email, string phone, DateTime dob, string gender, string address,
                           string shift)
            : base(id, fullName, username, password, email, phone, dob, gender, address)
        {
            Shift = shift;
        }

        public override string GetRole()
        {
            return "Stock Keeper";
        }

        // বাড়তি তথ্য হিসেবে শিফট (Day / Night)
        public override string ExtraInfo
        {
            get { return Shift; }
        }

        // Stock Keeper শুধু মাল ঢোকাতে পারে (Stock In)
        public override bool CanStockIn()
        {
            return true;
        }
    }
}