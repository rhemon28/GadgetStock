namespace GadgetStock
{
    // বাকি সব গ্যাজেটের জন্য (Power Bank, Smart Watch ইত্যাদি)
    public sealed class GeneralGadget : Product
    {
        public GeneralGadget(string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(name, brand, price, quantity, categoryId, supplierId)
        {
        }

        public GeneralGadget(int id, string name, string brand, decimal price, int quantity, int categoryId, int supplierId)
            : base(id, name, brand, price, quantity, categoryId, supplierId)
        {
        }

        // ওয়ারেন্টি ৬ মাস। GetTypeName() override করিনি, তাই বাবার "Gadget" নামটাই আসবে
        public override int GetWarrantyMonths()
        {
            return 6;
        }
    }
}