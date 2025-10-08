namespace Backend.API.Models
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CreatedBy { get; set; }

        public User CreatedByUser { get; set; } = null!;
        public ICollection<ProjectPhase> Phases { get; set; } = new List<ProjectPhase>();
        public ICollection<Defect> Defects { get; set; } = new List<Defect>();
    }
}
