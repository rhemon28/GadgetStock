using System;

namespace GadgetStock
{
    // Inheritance: BaseEntity থেকে
    public class User : BaseEntity
    {
        private string _username;
        private string _password;

        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim();
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Password cannot be empty.");
                _password = value;
            }
        }

        // Constructor overloading + constructor chaining (this / base)
        public User(string username, string password)
            : this(0, username, password)
        {
        }

        public User(int id, string username, string password)
            : base(id)
        {
            Username = username;
            Password = password;
        }

        // Overriding abstract method
        public override string GetInfo()
        {
            return "User: " + Username;
        }
    }
}