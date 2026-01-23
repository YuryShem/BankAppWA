using BankAppWA.Shared.Checks;

namespace BankAppWA.Shared.Tests.Checks
{
    public class BalanceChecksTests
    {
        [Theory]
        [InlineData(1, 1, 10)]
        public void IsAllowedOverdraftForAccount_ReturnsTrue(int accountId, int accountTypeId, decimal amount)
        {
            bool actual = BalanceChecks.IsAllowedOverdraft(accountId, accountTypeId, amount);

            Assert.True(actual);
        }

        [Theory]
        [InlineData(1, 1, 100)]
        public void IsAllowedOverdraftForAccount_ReturnsFalse(int accountId, int accountTypeId, decimal amount)
        {
            bool actual = BalanceChecks.IsAllowedOverdraft(accountId, accountTypeId, amount);

            Assert.False(actual);
        }
    }
}
