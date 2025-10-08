namespace Backend.API.Models
{
    public class DefectAttachment
    {
        public Guid Id { get; set; }
        public Guid DefectId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public Guid UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }

        public Defect Defect { get; set; } = null!;
        public User UploadedByUser { get; set; } = null!;
    }
}
