using ATMCustomerCrudTask24thOct.Models;
using Microsoft.EntityFrameworkCore;

namespace ATMCustomerCrudTask24thOct.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Accounts)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            //modelBuilder.Entity<Customer>().HasData(
            //    new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@email.com", Phone = "123-456-7890", Address = "123 Main St" },
            //    new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@email.com", Phone = "123-456-7891", Address = "456 Oak Ave" }
            //);

            //modelBuilder.Entity<Account>().HasData(
            //    new Account { Id = 1, AccountNumber = "ACC001", Balance = 1000.00m, CustomerId = 1, AccountType = "Savings" },
            //    new Account { Id = 2, AccountNumber = "ACC002", Balance = 2500.50m, CustomerId = 2, AccountType = "Savings" }
            //);
        }
    }
}