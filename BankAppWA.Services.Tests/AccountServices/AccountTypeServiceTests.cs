using BankAppWA.Services.AccountServices;

namespace BankAppWA.Services.Tests.AccountServices
{
    public class AccountTypeServiceTests
    {
        [Theory]
        [InlineData(1, "Checking")]
        [InlineData(2, "Saving")]
        public void GetAccountType_ByAccountTypeId_ReturnsStringAccountType(int accountTypeId, string expected)
        {
            string actual = AccountTypeService.GetAccountType(accountTypeId);

            Assert.Equal(expected, actual);
        }
    }
}
