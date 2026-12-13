using System;
using System.Runtime.InteropServices;

namespace GadgetStock
{
    // Static class: ক্যাটাগরির নাম দেখে সঠিক সাবক্লাসের অবজেক্ট বানায়
    public static class ProductFactory
    {
        public static Product Create(int id, string name, string brand, decimal price,
                                     int quantity, int categoryId, int supplierId, string categoryName)
        {
            Product p;
            string cat = (categoryName ?? "").Trim().ToLower();

            if (cat == "mobile")
                p = new MobilePhone(id, name, brand, price, quantity, categoryId, supplierId);
            else if (cat == "headphone")
                p = new Headphone(id, name, brand, price, quantity, categoryId, supplierId);
            else if (cat == "charger")
                p = new Charger(id, name, brand, price, quantity, categoryId, supplierId);
            else
                p = new GeneralGadget(id, name, brand, price, quantity, categoryId, supplierId);

            p.CategoryName = categoryName;
            return p;
        }
    }
}