using BankAppWA.Core.BalanceModels;
using BankAppWA.Services.AccountServices;
using BankAppWA.Services.BalanceServices;
using BankAppWA.Services.Exceptions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BankAppWA.Services.Tests.BalanceServices
{
    public class BalanceOperationsServiceTests
    {
        [Fact]
        public void GetBalance_ReturnsActualAccountBalancecWithIdEqualOne()
        {
            int id = 1;
            decimal expected = 40;

            decimal actual = BalanceOpertionsService.GetBalance(id);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetBalance_ThrowsAccountExceptionWhenIdIs100()
        {
            int id = 100;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => BalanceOpertionsService.GetBalance(id));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void Deposit_CheckAccountWithIdEqualOneBalanceAfterAdding20_Returns60() 
        {
            int id = 1;
            decimal amount = 30;
            decimal expected = 70;

            BalanceOpertionsService.Deposit(id, amount);
            decimal actual = BalanceOpertionsService.GetBalance(id);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Deposit_ThrowsAccountExceptionWhenIdIs100()
        {
            int id = 100;
            decimal amount = 10;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => BalanceOpertionsService.Deposit(id, amount));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void Withdraw_CheckAccountWithIdEqualOneBalanceAfterDecrease10_Returns39_5()
        {
            int id = 1;
            decimal amount = 15;
            decimal expected = 39.5M;

            BalanceOpertionsService.Withdraw(id, amount);
            decimal actual = BalanceOpertionsService.GetBalance(id);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Withdraw_ThrowsAccountExceptionWhenIdIs100()
        {
            int id = 100;
            decimal amount = 10;
            var expectedMessage = "There is no account with this ID.";

            var ex = Assert.Throws<AccountException>(() => BalanceOpertionsService.Withdraw(id, amount));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void Withdraw_ThrowsInsufficientFundsExceptionWhenAmountIs1000()
        {
            int id = 1;
            decimal amount = 1000;
            var expectedMessage = "There is insufficient funds on your balance.";

            var ex = Assert.Throws<InsufficientFundsException>(() => BalanceOpertionsService.Withdraw(id, amount));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void TransferMoney_AccountWithIdEqualOneBalanceAfterDecrease10Returns49_5_AccountWithIdEqual2BalanceAfterAdding10ReturnsNewBalance()
        {
            int outputId = 1;
            int inputId = 2;
            TransferModel transfer = new TransferModel() { Amount = 15, IBAN = 240827097991886860 };
            decimal expectedInput = 25;
            decimal expectedOutput = 54.5M;

            BalanceOpertionsService.TransferMoney(outputId, transfer);
            decimal actualInput = BalanceOpertionsService.GetBalance(inputId);
            decimal actualOutput = BalanceOpertionsService.GetBalance(outputId);

            Assert.Equal(expectedInput, actualInput);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public void TranferMoney_ThrowsTransferingMoneyExceptionWhenIdIs100()
        {
            int id = 100;
            TransferModel transferModel = new() { Amount = 15, IBAN = 240827097991886860 };
            var expectedMessage = $"You enter incorrect value ID or IBAN: {id}, {transferModel.IBAN}";

            var ex = Assert.Throws<TransferingMoneyException>(() => BalanceOpertionsService.TransferMoney(id, transferModel));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void TranferMoney_ThrowsTransferingMoneyExceptionWhenIbanIs100()
        {
            int id = 1;
            TransferModel transferModel = new() { Amount = 15, IBAN = 100 };
            var expectedMessage = $"You enter incorrect value ID or IBAN: {id}, {transferModel.IBAN}";

            var ex = Assert.Throws<TransferingMoneyException>(() => BalanceOpertionsService.TransferMoney(id, transferModel));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void TransferMoney_ThrowsInsufficientFundsExceptionWhenAmountIs1000()
        {
            int id = 1;
            decimal amount = 1000;
            var expectedMessage = "There is insufficient funds on your balance.";

            var ex = Assert.Throws<InsufficientFundsException>(() => BalanceOpertionsService.Withdraw(id, amount));

            Assert.Equal(expectedMessage, ex.Message);
        }

        public void GetTransferFee_Returns0_5WhenAccountTypeIdIs1()
        {
            int accountTypeId = 1;
            decimal expected = 0.5M;

            decimal actual = BalanceOpertionsService.GetTransferFee(accountTypeId);

            Assert.Equal(expected, actual);
        }
    }
}
