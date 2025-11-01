using System.ComponentModel.DataAnnotations;
using System.Security.Principal;


namespace LoanServiceAPI.Entities
{
    public class Customer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string? NationalId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<CustomerIdentity> Identities { get; set; } = new List<CustomerIdentity>();
        public ICollection<LoanApplication> Applications { get; set; } = new List<LoanApplication>();
    }
}