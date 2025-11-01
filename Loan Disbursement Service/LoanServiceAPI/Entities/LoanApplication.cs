using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public enum ApplicationStatus { Draft, Submitted, UnderReview, Approved, Rejected, Cancelled }


    public class LoanApplication
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int LoanPlanId { get; set; }
        public LoanPlan? LoanPlan { get; set; }
        public decimal RequestedAmount { get; set; }
        public int TermMonths { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;
        public int? Score { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}