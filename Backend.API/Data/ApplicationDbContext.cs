using Backend.API.Models;
using Microsoft.EntityFrameworkCore;
namespace Backend.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectPhase> ProjectPhases { get; set; }
        public DbSet<Defect> Defects { get; set; }
        public DbSet<DefectAttachment> DefectAttachments { get; set; }
        public DbSet<DefectComment> DefectComments { get; set; }
        public DbSet<DefectHistory> DefectHistory { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация таблицы Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasConversion<string>();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // CHECK constraint для ролей
                entity.HasCheckConstraint("CK_User_Role", "\"Role\" IN ('Manager', 'Engineer', 'Observer')");
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");

                // Связь с User (CreatedBy)
                entity.HasOne(p => p.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(p => p.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProjectPhase>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Order).IsRequired();

                // Связь с Project
                entity.HasOne(pp => pp.Project)
                    .WithMany(p => p.Phases)
                    .HasForeignKey(pp => pp.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Defect>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasConversion<string>();
                entity.Property(e => e.Priority).IsRequired().HasMaxLength(20).HasConversion<string>();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");

                // CHECK constraints
                entity.HasCheckConstraint("CK_Defect_Status", "\"Status\" IN ('New', 'InProgress', 'OnReview', 'Closed', 'Cancelled')");
                entity.HasCheckConstraint("CK_Defect_Priority", "\"Priority\" IN ('Low', 'Medium', 'High', 'Critical')");

                // Связи
                entity.HasOne(d => d.Project)
                    .WithMany(p => p.Defects)
                    .HasForeignKey(d => d.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.ProjectPhase)
                    .WithMany(p => p.Defects )
                    .HasForeignKey(d => d.ProjectPhaseId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(d => d.AssignedEngineer)
                    .WithMany()
                    .HasForeignKey(d => d.AssignedEngineerId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(d => d.Reporter)
                    .WithMany()
                    .HasForeignKey(d => d.ReporterId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DefectAttachment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(e => e.UploadedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(da => da.Defect)
                    .WithMany(d => d.Attachments)
                    .HasForeignKey(da => da.DefectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(da => da.UploadedByUser)
                    .WithMany()
                    .HasForeignKey(da => da.UploadedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DefectComment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.CommentText).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(dc => dc.Defect)
                    .WithMany(d => d.Comments)
                    .HasForeignKey(dc => dc.DefectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(dc => dc.Author)
                    .WithMany()
                    .HasForeignKey(dc => dc.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DefectHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(e => e.ChangedField).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ChangedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(dh => dh.Defect)
                    .WithMany()
                    .HasForeignKey(dh => dh.DefectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(dh => dh.ChangedByUser)
                    .WithMany()
                    .HasForeignKey(dh => dh.ChangedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
