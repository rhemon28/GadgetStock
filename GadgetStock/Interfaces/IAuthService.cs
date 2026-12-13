using System;

namespace GadgetStock
{
    public interface IAuthService
    {
        User Login(string username, string password);
    }
}
