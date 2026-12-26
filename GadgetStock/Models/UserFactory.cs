using System;

namespace GadgetStock
{
    // static ক্লাস: রোলের নাম দেখে সঠিক সাবক্লাসের object বানায়
    public static class UserFactory
    {
        public static User Create(string role, int id, string fullName, string username, string password,
                                  string email, string phone, DateTime dob, string gender, string address,
                                  string extraInfo)
        {
            if (role == "Admin")
            {
                return new AdminUser(id, fullName, username, password, email, phone, dob, gender, address);
            }
            else if (role == "Store Manager")
            {
                return new StoreManager(id, fullName, username, password, email, phone, dob, gender, address, extraInfo);
            }
            else if (role == "Stock Keeper")
            {
                return new StockKeeper(id, fullName, username, password, email, phone, dob, gender, address, extraInfo);
            }
            else if (role == "Salesperson")
            {
                return new Salesperson(id, fullName, username, password, email, phone, dob, gender, address, extraInfo);
            }
            else if (role == "Customer")
            {
                return new Customer(id, fullName, username, password, email, phone, dob, gender, address);
            }

            // কোনো রোলের সাথে না মিললে ভুল ধরা হবে
            throw new ArgumentException("Unknown role: " + role);
        }
    }
}