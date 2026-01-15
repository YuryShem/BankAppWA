namespace BankAppWA.Services.Exceptions
{
    public class CreatingAccountException : Exception
    {
        public int PersonId { get; set; }
        public int AccountTypeId { get; set; }

        public CreatingAccountException(int accountTypeId, int personId) : base("You enter incorrect value PersonId or AccountTypeId.") 
        {
            PersonId = personId;
            AccountTypeId = accountTypeId;
        }

        public CreatingAccountException(int accountTypeId, int personId, Exception inner) : base("You enter incorrect value PersonId or AccountTypeId.")
        {
            PersonId = personId;
            AccountTypeId = accountTypeId;
        }
    }
}
