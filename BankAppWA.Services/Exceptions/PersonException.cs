namespace BankAppWA.Services.Exceptions
{
    public class PersonException : Exception
    {
        public PersonException() : base("There is no person with this ID.") { }
        public PersonException(Exception inner) : base("There is no person with this ID.", inner) { }
    }
}
