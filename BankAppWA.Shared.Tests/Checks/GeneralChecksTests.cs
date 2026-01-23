using BankAppWA.Shared.Checks;

namespace BankAppWA.Shared.Tests.Checks
{
    public class GeneralChecksTests
    {
        [Theory]
        [InlineData(4)]
        public void IsNumberMoreThanZero_ReturnsTrue(int number)
        {
            bool actual = GeneralChecks.IsNumberMoreThenZero(number);

            Assert.True(actual);
        }

        [Theory]
        [InlineData(0)]
        public void IsNumberMoreThanZero_ReturnsFalse(int number)
        {
            bool actual = GeneralChecks.IsNumberMoreThenZero(number);

            Assert.False(actual);
        }
    }
}
