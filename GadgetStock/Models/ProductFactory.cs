namespace GadgetStock
{
    // static ক্লাস: new করতে হয় না, সরাসরি ProductFactory.Create(...) ডাকা যায়।
    // ক্যাটাগরির নাম দেখে ঠিক করে কোন সাবক্লাসের প্রোডাক্ট বানাবে
    public static class ProductFactory
    {
        public static Product Create(int id, string name, string brand, decimal price,
                                     int quantity, int categoryId, int supplierId, string categoryName)
        {
            // ক্যাটাগরির নাম ছোট হাতের অক্ষরে নিয়ে নেওয়া, যাতে বড়-ছোট হাতের ভুলে সমস্যা না হয়
            string cat = "";
            if (categoryName != null)
            {
                cat = categoryName.Trim().ToLower();
            }

            Product p;

            if (cat == "mobile")
            {
                p = new MobilePhone(id, name, brand, price, quantity, categoryId, supplierId);
            }
            else if (cat == "headphone")
            {
                p = new Headphone(id, name, brand, price, quantity, categoryId, supplierId);
            }
            else if (cat == "charger")
            {
                p = new Charger(id, name, brand, price, quantity, categoryId, supplierId);
            }
            else
            {
                p = new GeneralGadget(id, name, brand, price, quantity, categoryId, supplierId);
            }

            p.CategoryName = categoryName;
            return p;
        }
    }
}