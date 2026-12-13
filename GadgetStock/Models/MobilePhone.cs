namespace GadgetStock
{
    public sealed class MobilePhone : Product
    {
        public MobilePhone(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId) { }

        public MobilePhone(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId) { }

        public override int GetWarrantyMonths() { return 12; }

        public override string GetTypeName() { return "Mobile Phone"; }

        // base কল দেখানোর উদাহরণ
        public override string GetInfo()
        {
            return base.GetInfo() + " | " + GetTypeName() + ", " + GetWarrantyMonths() + " months warranty";
        }
    }
}