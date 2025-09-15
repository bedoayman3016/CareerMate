using CareerMate.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CareerMate.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // DbSets
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<JobPost> JobPosts => Set<JobPost>();
        public DbSet<Models.Application> Applications => Set<Models.Application>();
        public DbSet<Interview> Interviews => Set<Interview>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<ApplicationStatusChange> ApplicationStatusChanges => Set<ApplicationStatusChange>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // ===== Company =====
            b.Entity<Company>()
                .HasIndex(x => x.Name);

            b.Entity<Company>()
                .HasOne(c => c.Owner)
                .WithMany(u => u.Companies)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.SetNull); // لا تحذف الشركة بحذف المالك

            // ===== JobPost =====
            b.Entity<JobPost>()
                .HasOne(j => j.Company)
                .WithMany(c => c.JobPosts)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<JobPost>()
                .HasIndex(j => new { j.CompanyId, j.PostedAt });

            // ===== Application =====
            b.Entity<Application>()
                .HasOne(a => a.User)
                .WithMany(u => u.Applications)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Application>()
                .HasOne(a => a.JobPost)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobPostId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Application>()
                .HasIndex(a => new { a.UserId, a.JobPostId })
                .IsUnique();

            b.Entity<Application>()
                .HasIndex(a => a.Status);

            // ===== Interview =====
            b.Entity<Interview>()
                .HasOne(i => i.Application)
                .WithMany(a => a.Interviews)
                .HasForeignKey(i => i.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Interview>()
                .HasIndex(i => new { i.ApplicationId, i.ScheduledAt });

            // ===== Note =====
            b.Entity<Note>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notes)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade); // مسار كاسكيد واحد من AspNetUsers

            b.Entity<Note>()
                .HasOne(n => n.JobPost)
                .WithMany(j => j.Notes)
                .HasForeignKey(n => n.JobPostId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Note>()
                .HasOne(n => n.Application)
                .WithMany(a => a.Notes)
                .HasForeignKey(n => n.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Check: واحدة من JobPostId أو ApplicationId لازم تكون NOT NULL
            b.Entity<Note>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Note_Target",
                    "(JobPostId IS NOT NULL) OR (ApplicationId IS NOT NULL)"
                ));

            b.Entity<Note>()
                .HasIndex(n => new { n.UserId, n.CreatedAt });

            // ===== ApplicationStatusChange =====
            b.Entity<ApplicationStatusChange>()
                .HasOne(s => s.Application)
                .WithMany(a => a.StatusChanges)
                .HasForeignKey(s => s.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict); // مهم لتفادي multiple cascade paths

            b.Entity<ApplicationStatusChange>()
                .HasOne(s => s.ChangedByUser)
                .WithMany()
                .HasForeignKey(s => s.ChangedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            b.Entity<ApplicationStatusChange>()
                .HasIndex(s => new { s.ApplicationId, s.ChangedAt });
        }
    }
}
