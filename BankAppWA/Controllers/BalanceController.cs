using BankAppWA.Core.BalanceModels;
using BankAppWA.Services.BalanceServices;
using Microsoft.AspNetCore.Mvc;

namespace BankAppWA.Controllers
{
    [ApiController]
    [Route("api/balance")]
    public class BalanceController
    {
        [HttpGet("{id}")]
        public decimal GetBalance(int id)
        {
            return BalanceOpertionsService.GetBalance(id);
        }

        [HttpPost("deposit/{id}")]
        public decimal Deposit(int id, [FromBody] decimal amount)
        {
            BalanceOpertionsService.Deposit(id, amount);

            return BalanceOpertionsService.GetBalance(id);
        }

        [HttpPost("withdraw/{id}")]
        public decimal Withdraw(int id, [FromBody] decimal amount)
        {
            BalanceOpertionsService.Withdraw(id, amount);

            return BalanceOpertionsService.GetBalance(id);
        }

        [HttpPost("transfer/{id}")]
        public decimal TransferMoney(int id, [FromBody] TransferModel transferModel)
        {
            BalanceOpertionsService.TransferMoney(id, transferModel);

            return BalanceOpertionsService.GetBalance(id);
        }
    }
}
