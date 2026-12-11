using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserAccount _defaultAccount;

        public AuthService()
        {
            _defaultAccount = new UserAccount("Admin", "123");
        }

        public bool Authenticate(string username, string password)
        {
            return _defaultAccount.VerifyCredentials(username, password);
        }
    }
}
