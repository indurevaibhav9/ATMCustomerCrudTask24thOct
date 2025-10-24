using ATMCustomerCrudTask24thOct.Models;


namespace ATMCustomerCrudTask24thOct.Repository
{
    public interface IBankRepository
    {
        // Customer CRUD operations
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer> GetCustomerByIdAsync(int id);
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<Customer> UpdateCustomerAsync(Customer customer);
        Task<bool> DeleteCustomerAsync(int id);

        // Account operations
        Task<Account> CreateAccountAsync(int customerId, string accountType = "Savings");
        Task<Account> GetAccountByNumberAsync(string accountNumber);
        Task<Account> GetAccountByIdAsync(int id);
        Task<IEnumerable<Account>> GetCustomerAccountsAsync(int customerId);

        // ATM operations
        Task<Transaction> DepositAsync(string accountNumber, decimal amount, string description = "Deposit");
        Task<Transaction> WithdrawAsync(string accountNumber, decimal amount, string description = "Withdrawal");
        Task<decimal> GetBalanceAsync(string accountNumber);
        Task<IEnumerable<Transaction>> GetMiniStatementAsync(string accountNumber, int count = 10);
    }
}