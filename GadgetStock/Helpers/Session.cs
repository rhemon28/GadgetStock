namespace GadgetStock
{
    
    public static class Session
    {
        
        private static User _currentUser;

        
        public static User CurrentUser
        {
            get { return _currentUser; }
        }

        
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

        
        public static void Login(User user)
        {
            _currentUser = user;
        }

        
        public static void Logout()
        {
            _currentUser = null;
        }
    }
}