using BankAppWA.Core.AccountModels;
using BankAppWA.Infrastructure;
using BankAppWA.Services.AccountServices;
using BankAppWA.Services.Exceptions;
using System.Text.Json;

namespace BankAppWA.Services.Tests.AccountServices
{
    public class AccountServiceTests
    {
        [Fact]
        public void GetAccountView_AccountIdIs1_ReturnsAccountData()
        {
            int id = 1;
            AccountViewModel account = new()
            {
                AccountName = "PetrovUpdatedCheckingAccount",
                AccountType = "Checking",
                CreatedAt = DateTime.Parse("2026 - 01 - 15 10:31:08.6214723")
            };
            string expectedJson = JsonSerializer.Serialize(account);

            string actualJson = JsonSerializer.Serialize(AccountService.GetAccountView(id));

            Assert.Equal(expectedJson, actualJson);
        }

        [Fact]
        public void GetAccountView_InvalidAccountId_ThrowsAccountException()
        {
            int id = 100;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => AccountService.GetAccountView(id));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void UpdateAccount_AccountIdIs1_ChangeAcountName()
        {
            int id = 1;
            string newAccountName = "PetrovUpdatedCheckingAccount";
            string actualAccountName;

            AccountService.UpdateAccount(id, newAccountName);
            using (var context = new BankDbConnection())
            {
                var account = context.Accounts.Find(id);

                actualAccountName = account.AccountName;
            }

            Assert.Equal(newAccountName, actualAccountName);
        }

        [Fact]
        public void UpdateAccount_InvalidAccountId_ThrowsAccountException()
        {
            int id = 100;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => AccountService.GetAccountView(id));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void CreateAccount_InvalidAccountTypeId_ThrowsCreatingAccountException()
        {
            AccountCreatingModel account = new() { AccountTypeId = 100, AccountName = "Name", PersonId = 1 };
            var expectedMessage = "You enter incorrect value PersonId or AccountTypeId.";

            var ex = Assert.Throws<CreatingAccountException>(() => AccountService.CreateAccount(account));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void CreateAccount_InvalidPersonId_ThrowsCreatingAccountException()
        {
            AccountCreatingModel account = new() { AccountTypeId = 1, AccountName = "Name", PersonId = 100 };
            var expectedMessage = "You enter incorrect value PersonId or AccountTypeId.";

            var ex = Assert.Throws<CreatingAccountException>(() => AccountService.CreateAccount(account));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void RemoveAccount_InvalidAccountId_ThrowsAccountException()
        {
            int id = 100;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => AccountService.RemoveAccount(id));

            Assert.Equal(expectedMessage, ex.Message);
        }
    }
}
