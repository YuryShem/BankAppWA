namespace BankAppWA.Services.Exceptions
{
    public  class AccountException : Exception
    {
        public AccountException() : base("There is no account with this ID.") { }

        public AccountException(Exception inner) : base("There is no account with this ID.", inner) { }
    }
}
