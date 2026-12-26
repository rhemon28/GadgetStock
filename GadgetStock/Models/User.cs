using System;

namespace GadgetStock
{
    // abstract ক্লাস: সরাসরি new User() করা যাবে না,
    // AdminUser, Customer ইত্যাদি সাবক্লাস বানাতে হবে
    public abstract class User : BaseEntity
    {
        private string _fullName;
        private string _username;
        private string _password;

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Full name cannot be empty.");
                }
                _fullName = value.Trim();
            }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Username cannot be empty.");
                }
                _username = value.Trim();
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (value == null || value == "")
                {
                    throw new ArgumentException("Password cannot be empty.");
                }
                _password = value;
            }
        }

        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }

        // protected constructor: শুধু সাবক্লাস ডাকতে পারবে
        protected User(int id, string fullName, string username, string password,
                       string email, string phone, DateTime dob, string gender, string address)
            : base(id)
        {
            FullName = fullName;
            Username = username;
            Password = password;
            Email = email;
            Phone = phone;
            DOB = dob;
            Gender = gender;
            Address = address;
        }

        // abstract মেথড: প্রতিটা রোল নিজের নাম লিখবে
        public abstract string GetRole();

        // virtual প্রপার্টি: Branch / Shift / Counter, বাকিদের জন্য খালি লেখা
        public virtual string ExtraInfo
        {
            get { return ""; }
        }

        // virtual মেথড: ডিফল্টে কেউ কিছু করতে পারে না (false),
        // সাবক্লাস নিজের অনুমতিগুলো true করে নেয়
        public virtual bool CanManageCategories()
        {
            return false;
        }

        public virtual bool CanManageSuppliers()
        {
            return false;
        }

        public virtual bool CanManageProducts()
        {
            return false;
        }

        public virtual bool CanStockIn()
        {
            return false;
        }

        public virtual bool CanStockOut()
        {
            return false;
        }

        public virtual bool CanViewStockHistory()
        {
            return false;
        }

        public virtual bool CanRegisterUsers()
        {
            return false;
        }

        public override string GetInfo()
        {
            return FullName + " (" + GetRole() + ")";
        }
    }
}