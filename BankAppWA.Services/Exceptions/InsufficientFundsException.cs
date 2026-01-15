namespace BankAppWA.Services.Exceptions
{
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException() : base("There is insufficient funds on your balance.") { }

        public InsufficientFundsException(Exception inner) : base("There is insufficient funds on your balance.", inner) { }
    }
}
