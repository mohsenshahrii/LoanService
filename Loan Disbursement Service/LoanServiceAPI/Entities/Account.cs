using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public class Account
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public string BankName { get; set; } = null!;
        // For demo we store encrypted value via EncryptionService
        public string EncryptedIban { get; set; } = null!;
        public bool IsPrimary { get; set; } = true;
        public bool Verified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}