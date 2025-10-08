namespace Backend.API.Models
{
    public class DefectHistory
    {
        public Guid Id { get; set; }
        public Guid DefectId { get; set; }
        public Guid ChangedBy { get; set; }
        public string ChangedField { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime ChangedAt { get; set; }

        public Defect Defect { get; set; } = null!;
        public User ChangedByUser { get; set; } = null!;
    }
}
