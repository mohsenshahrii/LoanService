using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace LoanServiceAPI.Entities
{
    public enum IdentityType { OTP, Document, Face, BankAccount, CreditBureau }
    public enum IdentityStatus { Pending, Verified, Failed }


    public class CustomerIdentity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public IdentityType Type { get; set; }
        public IdentityStatus Status { get; set; } = IdentityStatus.Pending;
        public string? ProviderResponseJson { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}