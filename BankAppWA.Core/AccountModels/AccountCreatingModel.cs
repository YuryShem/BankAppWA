namespace BankAppWA.Core.AccountModels
{
    public class AccountCreatingModel
    {
        public int PersonId { get; set; }
        public string AccountType { get { return "1. Checking\n2. Saving\n3. Business"; } }
        public int AccountTypeId { get; set; }
        public string AccountName { get; set; }
    }
}
