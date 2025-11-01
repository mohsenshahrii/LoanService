using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public enum DisbursementStatus { Pending, Success, Failed }


    public class Disbursement
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid LoanId { get; set; }
        public Loan? Loan { get; set; }
        public decimal Amount { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DisbursementStatus Status { get; set; } = DisbursementStatus.Pending;
        public string? ExternalReference { get; set; }
        public string? ResponseJson { get; set; }
        public string IdempotencyKey { get; set; } = null!;
    }
}