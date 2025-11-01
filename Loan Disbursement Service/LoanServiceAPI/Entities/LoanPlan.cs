using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public class LoanPlan
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal InterestRateAnnual { get; set; }
        public int MinTermMonths { get; set; }
        public int MaxTermMonths { get; set; }
        public string? EligibilityRulesJson { get; set; }
    }
}