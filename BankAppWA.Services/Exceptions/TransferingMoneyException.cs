namespace BankAppWA.Services.Exceptions
{
    public class TransferingMoneyException : Exception
    {
        public int Id { get; set; }
        public long IBAN { get; set; }

        public TransferingMoneyException(int id, long iban) : base($"You enter incorrect value ID or IBAN: {id}, {iban}") 
        { 
            Id = id;
            IBAN = iban;
        }

        public TransferingMoneyException(int id, long iban, Exception inner) : base($"You enter incorrect value ID or IBAN: {id}, {iban}", inner) 
        {
            Id = id;
            IBAN = iban;
        }
    }
}
