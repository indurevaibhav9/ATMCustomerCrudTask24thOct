using System.ComponentModel.DataAnnotations;

namespace ATMCustomerCrudTask24thOct.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string TransactionType { get; set; } // Deposit, Withdrawal

        [Required]
        public string Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        // Foreign key
        public int AccountId { get; set; }

        // Navigation property
        public virtual Account Account { get; set; }
    }
}