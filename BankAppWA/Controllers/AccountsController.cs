using BankAppWA.Core.AccountModels;
using BankAppWA.Services.AccountServices;
using Microsoft.AspNetCore.Mvc;

namespace BankAppWA.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : Controller
    {
        [HttpGet]
        public List<AccountViewModel> GetAccounts()
        {
            return AccountService.GetAccounts(AccountService.GetDbAccounts());
        }

        [HttpGet("personAccounts/{id}")]
        public List<AccountViewModel> GetPersonAccounts(int id)
        {
            return AccountService.GetAccounts(AccountService.GetDbAccounts(id));
        }

        [HttpGet("{id}")]
        public AccountViewModel GetAccount(int id)
        {
            return AccountService.GetAccountView(id);
        }

        [HttpPost]
        public AccountViewModel CreateAccount(AccountCreatingModel account)
        {
            return AccountService.GetAccountView(AccountService.CreateAccount(account));
        }

        [HttpPut("{id}")]
        public AccountViewModel UpdateAccount(int id, [FromBody] string accountName)
        {
            AccountService.UpdateAccount(id, accountName);

            return AccountService.GetAccountView(id);
        }

        [HttpDelete("{id}")]
        public void DeleteAccount(int id)
        {
            AccountService.RemoveAccount(id);
        }
    }
}
