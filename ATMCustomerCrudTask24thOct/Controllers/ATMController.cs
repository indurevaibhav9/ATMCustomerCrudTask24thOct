using Microsoft.AspNetCore.Mvc;

using ATMCustomerCrudTask24thOct.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ATMCustomerCrudTask24thOct.Controllers
{
    public class ATMController : Controller
    {
        private readonly IBankRepository _repository;

        public ATMController(IBankRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Deposit()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Deposit(string accountNumber, decimal amount, string description)
        {
            try
            {
                var transaction = await _repository.DepositAsync(accountNumber, amount, description);
                ViewBag.SuccessMessage = $"Successfully deposited ${amount} to account {accountNumber}";
                ViewBag.TransactionId = transaction.Id;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View();
        }

        [HttpGet]
        public IActionResult Withdraw()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Withdraw(string accountNumber, decimal amount, string description)
        {
            try
            {
                var transaction = await _repository.WithdrawAsync(accountNumber, amount, description);
                ViewBag.SuccessMessage = $"Successfully withdrew ${amount} from account {accountNumber}";
                ViewBag.TransactionId = transaction.Id;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View();
        }

        [HttpGet]
        public IActionResult Balance()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Balance(string accountNumber)
        {
            try
            {
                var balance = await _repository.GetBalanceAsync(accountNumber);
                ViewBag.Balance = balance;
                ViewBag.AccountNumber = accountNumber;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View();
        }

        [HttpGet]
        public IActionResult MiniStatement()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MiniStatement(string accountNumber)
        {
            try
            {
                var transactions = await _repository.GetMiniStatementAsync(accountNumber);
                ViewBag.Transactions = transactions;
                ViewBag.AccountNumber = accountNumber;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View();
        }
    }
}