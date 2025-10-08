namespace Backend.API.Models
{
    public class ProjectPhase
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly? PlannedStartDate { get; set; }
        public DateOnly? PlannedEndDate { get; set; }
        public DateOnly? ActualStartDate { get; set; }
        public DateOnly? ActualEndDate { get; set; }
        public int Order { get; set; }

        public Project Project { get; set; } = null!;
        public ICollection<Defect> Defects { get; set; } = new List<Defect>();
    }
}
