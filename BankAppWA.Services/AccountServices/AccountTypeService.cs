using BankAppWA.Infrastructure;

namespace BankAppWA.Services.AccountServices
{
    public class AccountTypeService
    {
        public static string GetAccountType(int accountTypeId)
        {
            using (var context = new BankDbConnection())
            {
                var accountType = context.AccountType.Find(accountTypeId);

                return accountType.AccountType;
            }
        }
    }
}
