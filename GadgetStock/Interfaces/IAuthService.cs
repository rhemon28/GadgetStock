namespace GadgetStock
{
    // interface: একটা চুক্তি। যে ক্লাস এটা নেবে, তাকে Login() মেথড বানাতেই হবে
    public interface IAuthService
    {
        User Login(string username, string password);
    }
}