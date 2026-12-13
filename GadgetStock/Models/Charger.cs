namespace GadgetStock
{
    public sealed class Charger : Product
    {
        public Charger(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId) { }

        public Charger(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId) { }

        public override int GetWarrantyMonths() { return 3; }

        public override string GetTypeName() { return "Charger"; }
    }
}