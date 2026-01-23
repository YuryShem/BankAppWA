namespace BankAppWA.Shared.Tests
{
    public class GeneratingDataChecks
    {
        [Fact]
        public void CreateRandomIban_ReturnsValueInRange()
        {
            long min = 100000000000000000;
            long max = 999999999999999999;

            for (int i = 0; i < 100; i++)
            {
                long iban = GeneratingData.CreateIBAN();
                Assert.InRange(iban, min, max);
            }
        }

        [Fact]
        public void CreateRandomUniqueIban_ReturnsValueInRange()
        {
            long min = 100000000000000000;
            long max = 999999999999999999;

            for (int i = 0; i < 100; i++)
            {
                long iban = GeneratingData.CreateUniqueIBAN();
                Assert.InRange(iban, min, max);
            }
        }
    }
}
