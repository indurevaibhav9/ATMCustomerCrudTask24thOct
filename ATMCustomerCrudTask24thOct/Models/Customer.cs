using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ATMCustomerCrudTask24thOct.Models
{
        public class Customer
        {
            public int Id { get; set; }

            [Required]
            [StringLength(100)]
        [DisplayName("First Name")]
            public string FirstName { get; set; }

            [Required]
            [StringLength(100)]
        [DisplayName("Last Name")]
            public string LastName { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [Phone]
            public string Phone { get; set; }

            [Required]
            [StringLength(200)]
            public string Address { get; set; }

        [DisplayName("Enter Date")]
            public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

            // Navigation property
            public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
        }
    
}
