using ATMCustomerCrudTask24thOct.Data;
using ATMCustomerCrudTask24thOct.Models;
using ATMCustomerCrudTask24thOct.Repository;
using Microsoft.EntityFrameworkCore;


namespace ATMCustomerCrudTask24thOct.Repository
{
    public class BankRepository : IBankRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly Random _random = new Random();

        public BankRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Customer CRUD operations
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .Include(c => c.Accounts)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.Accounts)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            // Add customer first
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // Automatically create a savings account for the new customer
            await CreateAccountAsync(customer.Id, "Savings");

            return customer;
        }

        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            var existingCustomer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == customer.Id);

            if (existingCustomer == null)
                return null;

            _context.Entry(existingCustomer).CurrentValues.SetValues(customer);
            await _context.SaveChangesAsync();
            return existingCustomer;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        // Account operations
        public async Task<Account> CreateAccountAsync(int customerId, string accountType = "Savings")
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                throw new ArgumentException("Customer not found");

            // Generate unique account number
            string accountNumber;
            bool isUnique;

            do
            {
                accountNumber = GenerateAccountNumber();
                isUnique = !await _context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber);
            } while (!isUnique);

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                Balance = 0,
                CustomerId = customerId,
                CreatedDate = DateTime.UtcNow
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return account;
        }

        private string GenerateAccountNumber()
        {
            // Generate account number in format: ACCXXXXXXX where X is digit
            return $"ACC{_random.Next(1000000, 9999999)}";
        }

        public async Task<Account> GetAccountByNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                .Include(a => a.Customer)
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task<Account> GetAccountByIdAsync(int id)
        {
            return await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Account>> GetCustomerAccountsAsync(int customerId)
        {
            return await _context.Accounts
                .Where(a => a.CustomerId == customerId)
                .Include(a => a.Transactions)
                .AsNoTracking()
                .ToListAsync();
        }

        // ATM operations (keep the existing implementations)
        public async Task<Transaction> DepositAsync(string accountNumber, decimal amount, string description = "Deposit")
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero");

            var account = await GetAccountByNumberAsync(accountNumber);
            if (account == null)
                throw new ArgumentException("Account not found");

            account.Balance += amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionType = "Deposit",
                Description = description,
                AccountId = account.Id,
                TransactionDate = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        public async Task<Transaction> WithdrawAsync(string accountNumber, decimal amount, string description = "Withdrawal")
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than zero");

            var account = await GetAccountByNumberAsync(accountNumber);
            if (account == null)
                throw new ArgumentException("Account not found");

            if (account.Balance < amount)
                throw new InvalidOperationException("Insufficient funds");

            account.Balance -= amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionType = "Withdrawal",
                Description = description,
                AccountId = account.Id,
                TransactionDate = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        public async Task<decimal> GetBalanceAsync(string accountNumber)
        {
            var account = await GetAccountByNumberAsync(accountNumber);
            return account?.Balance ?? 0;
        }

        public async Task<IEnumerable<Transaction>> GetMiniStatementAsync(string accountNumber, int count = 10)
        {
            var account = await GetAccountByNumberAsync(accountNumber);
            if (account == null)
                return Enumerable.Empty<Transaction>();

            return await _context.Transactions
                .Where(t => t.AccountId == account.Id)
                .OrderByDescending(t => t.TransactionDate)
                .Take(count)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}