using BankAppWA.Infrastructure;
using BankAppWA.Shared.Checks;

namespace BankAppWA.Shared
{
    public class GeneratingData
    {
        public static long CreateUniqueIBAN()
        {
            bool isUniqueIBAN;
            long iban;

            using (var context = new BankDbConnection())
            {
                do
                {
                    iban = CreateIBAN();
                    var accounts = context.Accounts.Where(l => l.IBAN == iban).ToList();
                    isUniqueIBAN = GeneralChecks.IsNumberMoreThenZero(accounts.Count);
                }
                while (isUniqueIBAN);
            }

            return iban;
        }

        public static long CreateIBAN()
        {
            long min = 100000000000000000;
            long max = 999999999999999999;
            Random random = new Random();
            byte[] buf = new byte[8];

            random.NextBytes(buf);
            long longRand = BitConverter.ToInt64(buf, 0);

            return Math.Abs(longRand % (max - min)) + min;
        }
    }
}
