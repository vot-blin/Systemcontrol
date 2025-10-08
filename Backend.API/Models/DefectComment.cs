namespace Backend.API.Models
{
    public class DefectComment
    {
        public Guid Id { get; set; }
        public Guid DefectId { get; set; }
        public Guid AuthorId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public Defect Defect { get; set; } = null!;
        public User Author { get; set; } = null!;
    }
}
