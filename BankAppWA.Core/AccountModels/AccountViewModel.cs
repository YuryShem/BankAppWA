using BankAppWA.Core.PersonModels;

namespace BankAppWA.Core.AccountModels
{
    public class AccountViewModel
    {
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
