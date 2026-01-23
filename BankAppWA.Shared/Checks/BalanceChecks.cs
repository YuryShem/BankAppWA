using BankAppWA.Infrastructure;

namespace BankAppWA.Shared.Checks
{
    public class BalanceChecks
    {
        public static bool IsAllowedOverdraft(int accountId, int accountTypeId, decimal amount)
        {
            using (var context = new BankDbConnection())
            {
                var balance = context.AccountBalance.Where(a => a.AccountId == accountId).First();
                var accountType = context.AccountType.Find(accountTypeId);

                return balance.Balance - amount > accountType.Overdraft ? true : false;
            }
        }
    }
}
