using System.ComponentModel.DataAnnotations;
namespace ATMCustomerCrudTask24thOct.Models

{
    public class Account
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string AccountNumber { get; set; }

        [Required]
        public decimal Balance { get; set; } = 0;

        [Required]
        public string AccountType { get; set; } = "Savings"; // Savings, Current

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Foreign key
        public int CustomerId { get; set; }

        // Navigation properties
        public virtual Customer Customer { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
