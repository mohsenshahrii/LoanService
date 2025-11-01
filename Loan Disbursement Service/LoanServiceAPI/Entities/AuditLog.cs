using System.ComponentModel.DataAnnotations;


namespace LoanServiceAPI.Entities
{
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string EntityType { get; set; } = null!;
        public string EntityId { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string? RequestPayload { get; set; }
        public string? ResponsePayload { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}