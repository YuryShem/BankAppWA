using BankAppWA.Core.AccountModels;
using BankAppWA.Infrastructure;
using BankAppWA.Services.Exceptions;
using BankAppWA.Shared;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BankAppWA.Services.AccountServices
{
    public class AccountService
    {
        public static AccountViewModel GetAccountView(int id)
        {
            AccountViewModel account = new AccountViewModel();
            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbAccount = context.Accounts.Find(id);
                    var dbAccountType = context.AccountType.Find(dbAccount.AccountTypeId);

                    account.AccountName = dbAccount.AccountName;
                    account.AccountType = dbAccountType.AccountType;
                    account.CreatedAt = dbAccount.TimeOfCreation;
                }

                return account;
            }
            catch (AccountException)
            {
                throw;
            }
        }

        public static List<AccountViewModel> GetAccounts(List<AccountsTable> dbAccounts)
        {
            List<AccountViewModel> accounts = new List<AccountViewModel>();

            foreach (var dbAccount in dbAccounts)
            {
                AccountViewModel account = new AccountViewModel();

                account.AccountName = dbAccount.AccountName;
                account.AccountType = AccountTypeService.GetAccountType(dbAccount.AccountTypeId);
                account.CreatedAt = dbAccount.TimeOfCreation;

                accounts.Add(account);
            }

            return accounts;
        }
        
        public static List<AccountsTable> GetDbAccounts(int personId)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbAccounts = context.Accounts.Where(a => a.PersonId == personId).ToList();

                    return dbAccounts;
                }
            }
            catch (PersonException)
            {
                throw;
            }
        }

        public static List<AccountsTable> GetDbAccounts()
        {
            using (var context = new BankDbConnection())
            {
                var dbAccounts = context.Accounts.ToList();

                return dbAccounts;
            }
        }

        public static int CreateAccount(AccountCreatingModel account)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbAccount = new AccountsTable
                    {
                        AccountName = account.AccountName,
                        AccountTypeId = account.AccountTypeId,
                        PersonId = account.PersonId,
                        TimeOfCreation = DateTime.Now,
                        IBAN = GenerateData.CreateUniqueIBAN()
                    };

                    context.Accounts.Add(dbAccount);
                    context.SaveChanges();

                    var balance = new AccountBalanceTable
                    {
                        AccountId = dbAccount.AccountId
                    };

                    context.AccountBalance.Add(balance);
                    context.SaveChanges();

                    return dbAccount.AccountId;
                }
        }
            catch (DbUpdateException ex)
            {
                throw new CreatingAccountException(account.AccountTypeId, account.PersonId, ex);
            }
        }

        public static void UpdateAccount(int accountId, string accountName)
        {
            try {
                using (var context = new BankDbConnection())
                {
                    var account = context.Accounts.Find(accountId);

                    account.AccountName = accountName;
                    context.SaveChanges();
                }
            }
            catch (AccountException)
            {
                throw;
            }
        }

        public static void RemoveAccount(int accountId)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var account = context.Accounts.Find(accountId);
                    var accountBalance = context.AccountBalance.Where(a => a.AccountId == accountId).First();

                    context.Accounts.Remove(account);
                    context.AccountBalance.Remove(accountBalance);
                    context.SaveChanges();
                }
            }
            catch (AccountException)
            {
                throw;
            }
        }
    }
}
