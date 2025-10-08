namespace Backend.API.Models
{
    public class Defect
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid? ProjectPhaseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "New";
        public string Priority { get; set; } = "Medium";
        public Guid? AssignedEngineerId { get; set; }
        public Guid ReporterId { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Project Project { get; set; } = null!;
        public ProjectPhase? ProjectPhase { get; set; }
        public User? AssignedEngineer { get; set; }
        public User Reporter { get; set; } = null!;
        public ICollection<DefectAttachment> Attachments { get; set; } = new List<DefectAttachment>();
        public ICollection<DefectComment> Comments { get; set; } = new List<DefectComment>();
    }
}
