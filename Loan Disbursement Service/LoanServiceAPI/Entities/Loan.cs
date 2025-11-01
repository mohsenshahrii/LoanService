using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public enum LoanStatus { Active, Closed, Defaulted }


    public class Loan
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }
        public LoanApplication? Application { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public decimal OutstandingBalance { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Active;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public ICollection<Disbursement> Disbursements { get; set; } = new List<Disbursement>();
    }
}