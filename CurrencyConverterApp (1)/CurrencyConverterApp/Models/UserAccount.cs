namespace CurrencyConverterApp.Models
{
    public class UserAccount
    {
        private string _username;
        private string _password;

        public string Username
        {
            get { return _username; }
            private set { _username = value; }
        }

        public UserAccount(string username, string password)
        {
            _username = username;
            _password = password;
        }

        public virtual bool VerifyCredentials(string username, string password)
        {
            return string.Equals(_username, username?.Trim(), System.StringComparison.Ordinal)
                && string.Equals(_password, password, System.StringComparison.Ordinal);
        }
    }
}
