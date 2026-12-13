namespace GadgetStock
{
    public sealed class GeneralGadget : Product
    {
        public GeneralGadget(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId) { }

        public GeneralGadget(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId) { }

        public override int GetWarrantyMonths() { return 6; }
    }
}