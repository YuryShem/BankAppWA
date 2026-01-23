using BankAppWA.Core.BalanceModels;
using BankAppWA.Infrastructure;
using BankAppWA.Services.Exceptions;
using BankAppWA.Shared.Checks;

namespace BankAppWA.Services.BalanceServices
{
    public class BalanceOpertionsService
    {
        public static decimal GetBalance(int accountId)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var balance = context.AccountBalance.Where(a => a.AccountId == accountId).First();

                    return balance.Balance;
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new AccountException(ex);
            }
        }

        public static void Deposit(int accountId, decimal amount)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var balance = context.AccountBalance.Where(a => a.AccountId == accountId).First();

                    balance.Balance += amount;
                    context.SaveChanges();
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new AccountException(ex);
            }
        }

        public static void Withdraw(int accountId, decimal amount)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var account = context.Accounts.Find(accountId);
                    var balance = context.AccountBalance.Where(a => a.AccountId == accountId).First();

                    if (BalanceChecks.IsAllowedOverdraft(accountId, account.AccountTypeId, amount))
                    {
                        balance.Balance -= amount;
                        context.SaveChanges();
                    }
                    else
                    {
                        throw new InsufficientFundsException();
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new AccountException(ex);
            }
        }

        public static void TransferMoney(int accountId, TransferModel transferModel)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var outputAccount = context.Accounts.Find(accountId);
                    var inputAccount = context.Accounts.Where(a => a.IBAN == transferModel.IBAN).First();
                    var outputBalance = context.AccountBalance.Where(a => a.AccountId == outputAccount.AccountId).First();
                    var inputBalance = context.AccountBalance.Where(a => a.AccountId == inputAccount.AccountId).First();

                    if (BalanceChecks.IsAllowedOverdraft(accountId, outputAccount.AccountTypeId, transferModel.Amount))
                    {
                        outputBalance.Balance -= (transferModel.Amount + GetTransferFee(outputAccount.AccountTypeId));
                        inputBalance.Balance += transferModel.Amount;
                        context.SaveChanges();
                    }
                    else
                    {
                        throw new InsufficientFundsException();
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new TransferingMoneyException(accountId, transferModel.IBAN, ex);
            }
        }

        public static decimal GetTransferFee(int accountTypeId)
        {
            decimal fee;

            using (var context = new BankDbConnection())
            {
                var accountType = context.AccountType.Find(accountTypeId);

                fee = accountType.TransferFee;
            }

            return fee;
        }
    }
}
