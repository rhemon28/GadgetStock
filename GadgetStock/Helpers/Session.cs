namespace GadgetStock
{
    // static ক্লাস: এখন কে লগইন করে আছে সেটা মনে রাখে
    public static class Session
    {
        // বর্তমান ইউজার এখানে থাকে, বাইরে থেকে সরাসরি ছোঁয়া যায় না
        private static User _currentUser;

        // বাইরে থেকে শুধু দেখা যায়
        public static User CurrentUser
        {
            get { return _currentUser; }
        }

        // কেউ লগইন করে আছে কিনা
        public static bool IsLoggedIn
        {
            get
            {
                if (_currentUser != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // লগইন করলে ইউজারকে মনে রাখা
        public static void Login(User user)
        {
            _currentUser = user;
        }

        // লগআউট করলে ভুলে যাওয়া
        public static void Logout()
        {
            _currentUser = null;
        }
    }
}