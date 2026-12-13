namespace GadgetStock
{
    public sealed class Headphone : Product
    {
        public Headphone(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId) { }

        public Headphone(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId) { }

        public override int GetWarrantyMonths() { return 6; }

        public override string GetTypeName() { return "Headphone"; }
    }
}