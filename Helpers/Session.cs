namespace GadgetStock
{
    // Static class: কোনো অবজেক্ট বানানো যায় না, বর্তমান লগইন ইউজার ধরে রাখে
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void Login(User user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}