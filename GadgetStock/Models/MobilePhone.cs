namespace GadgetStock
{
    // MobilePhone ক্লাস Product থেকে ইনহেরিট করেছে
    public sealed class MobilePhone : Product
    {
        // constructor ১: id ছাড়া
        public MobilePhone(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId)
        {
        }

        // constructor ২: id সহ
        public MobilePhone(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId)
        {
        }

        // মোবাইলের ওয়ারেন্টি ১২ মাস (abstract মেথডটা এখানে লেখা হলো)
        public override int GetWarrantyMonths()
        {
            return 12;
        }

        public override string GetTypeName()
        {
            return "Mobile Phone";
        }

        // base মানে বাবা-ক্লাস (Product): আগে তার GetInfo() চালিয়ে, তারপর নিজের অংশ জুড়ে দেওয়া
        public override string GetInfo()
        {
            return base.GetInfo() + " | " + GetTypeName() + ", " + GetWarrantyMonths() + " months warranty";
        }
    }
}