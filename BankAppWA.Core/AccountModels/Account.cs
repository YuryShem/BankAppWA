using BankAppWA.Core.PersonModels;
using BankAppWA.Infrastructure;

namespace BankAppWA.Core.AccountModels
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public int PersonId { get; set; }
        public Person Person { get; set; }
        public int AccountTypeId { get; set; }
        public string AccountType { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public long IBAN { get; set; }
    }
}
