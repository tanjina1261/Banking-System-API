using Microsoft.AspNetCore.Mvc;
using BankingApi.Models;

namespace BankingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private static List<Account> accounts = new List<Account>();

        // GET: api/account
        [HttpGet]
        public List<Account> GetAccounts()
        {
            return accounts;
        }

        // POST: api/account
        [HttpPost]
        public string CreateAccount(Account account)
        {
            accounts.Add(account);
            return "Account created successfully";
        }

        // 👉 ADD DEPOSIT HERE
        [HttpPost("deposit")]
        public string Deposit(int id, double amount)
        {
            var account = accounts.Find(a => a.Id == id);

            if (account == null)
                return "Account not found";

            account.Balance += amount;
            return "Deposit successful";
        }

        // 👉 ADD WITHDRAW HERE
        [HttpPost("withdraw")]
        public string Withdraw(int id, double amount)
        {
            var account = accounts.Find(a => a.Id == id);

            if (account == null)
                return "Account not found";

            if (account.Balance < amount)
                return "Insufficient balance";

            account.Balance -= amount;
            return "Withdraw successful";
        }
        

        [HttpPost("transfer")]
        public string Transfer(int fromId, int toId, double amount)
        {
           var sender = accounts.Find(a => a.Id == fromId);
           var receiver = accounts.Find(a => a.Id == toId);

           if (sender == null || receiver == null)
              return "One or both accounts not found";

           if (sender.Balance < amount)
              return "Insufficient balance";

           sender.Balance -= amount;
           receiver.Balance += amount;

           return "Transfer successful";
        }
    
    
    }


}