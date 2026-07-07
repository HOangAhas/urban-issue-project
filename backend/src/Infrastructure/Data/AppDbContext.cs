using Microsoft.EntityFrameworkCore;
using UrbanIssue.Domain.Entities;
using UrbanIssue.Domain.Enums;

namespace UrbanIssue.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentCategory> DepartmentCategories => Set<DepartmentCategory>();
    public DbSet<DepartmentArea> DepartmentAreas => Set<DepartmentArea>();
    public DbSet<RoutingRule> RoutingRules => Set<RoutingRule>();
    public DbSet<SLAConfig> SlaConfigs => Set<SLAConfig>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ReportImage> ReportImages => Set<ReportImage>();
    public DbSet<StatusUpdate> StatusUpdates => Set<StatusUpdate>();
    public DbSet<StatusUpdateImage> StatusUpdateImages => Set<StatusUpdateImage>();
    public DbSet<Upvote> Upvotes => Set<Upvote>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<AssignmentHistory> AssignmentHistories => Set<AssignmentHistory>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<EscalationLog> EscalationLogs => Set<EscalationLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Role Mappings
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.Name).IsUnique();
            entity.Property(r => r.Name).HasMaxLength(50).IsRequired();
            entity.Property(r => r.Description).HasMaxLength(255);
        });

        // 2. User Mappings
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(u => u.PhoneNumber).HasMaxLength(20);

            entity.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 3. RefreshToken Mappings
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(rt => rt.Id);
            entity.Property(rt => rt.TokenHash).HasMaxLength(255).IsRequired();
            
            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 4. Category Mappings
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.Name).IsUnique();
            entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        // 5. Area Mappings
        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.Code).IsUnique();
            entity.Property(a => a.Name).HasMaxLength(100).IsRequired();
            entity.Property(a => a.Code).HasMaxLength(20).IsRequired();

            entity.HasOne(a => a.ParentArea)
                .WithMany(a => a.ChildAreas)
                .HasForeignKey(a => a.ParentAreaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. Department Mappings
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.HasIndex(d => d.Name).IsUnique();
            entity.Property(d => d.Name).HasMaxLength(150).IsRequired();
        });

        // 7. DepartmentCategory Mappings (Many-to-Many Bridge)
        modelBuilder.Entity<DepartmentCategory>(entity =>
        {
            entity.HasKey(dc => new { dc.DepartmentId, dc.CategoryId });

            entity.HasOne(dc => dc.Department)
                .WithMany(d => d.DepartmentCategories)
                .HasForeignKey(dc => dc.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(dc => dc.Category)
                .WithMany(c => c.DepartmentCategories)
                .HasForeignKey(dc => dc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 8. DepartmentArea Mappings (Many-to-Many Bridge)
        modelBuilder.Entity<DepartmentArea>(entity =>
        {
            entity.HasKey(da => new { da.DepartmentId, da.AreaId });

            entity.HasOne(da => da.Department)
                .WithMany(d => d.DepartmentAreas)
                .HasForeignKey(da => da.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(da => da.Area)
                .WithMany(a => a.DepartmentAreas)
                .HasForeignKey(da => da.AreaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 9. RoutingRule Mappings
        modelBuilder.Entity<RoutingRule>(entity =>
        {
            entity.HasKey(rr => rr.Id);
            entity.HasIndex(rr => new { rr.CategoryId, rr.AreaId, rr.DepartmentId }).IsUnique();

            entity.HasOne(rr => rr.Category)
                .WithMany(c => c.RoutingRules)
                .HasForeignKey(rr => rr.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rr => rr.Area)
                .WithMany(a => a.RoutingRules)
                .HasForeignKey(rr => rr.AreaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rr => rr.Department)
                .WithMany(d => d.RoutingRules)
                .HasForeignKey(rr => rr.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 10. SLAConfig Mappings
        modelBuilder.Entity<SLAConfig>(entity =>
        {
            entity.HasKey(sc => sc.Id);
            entity.HasIndex(sc => new { sc.CategoryId, sc.Priority }).IsUnique();

            entity.Property(sc => sc.Priority)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(sc => sc.Category)
                .WithMany(c => c.SlaConfigs)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 11. Report Mappings
        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Title).HasMaxLength(150).IsRequired();
            entity.Property(r => r.Address).HasMaxLength(255).IsRequired();
            entity.Property(r => r.Latitude).HasColumnType("decimal(9,6)").IsRequired();
            entity.Property(r => r.Longitude).HasColumnType("decimal(9,6)").IsRequired();

            entity.Property(r => r.Priority)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Relationships
            entity.HasOne(r => r.Citizen)
                .WithMany(u => u.ReportedReports)
                .HasForeignKey(r => r.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Category)
                .WithMany(c => c.Reports)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Area)
                .WithMany(a => a.Reports)
                .HasForeignKey(r => r.AreaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Department)
                .WithMany(d => d.Reports)
                .HasForeignKey(r => r.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(r => r.AssignedStaff)
                .WithMany(u => u.AssignedReports)
                .HasForeignKey(r => r.AssignedStaffId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(r => r.DuplicateOfReport)
                .WithMany(r => r.DuplicateReports)
                .HasForeignKey(r => r.DuplicateOfReportId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            entity.HasIndex(r => new { r.Status, r.CreatedAt });
            entity.HasIndex(r => new { r.CategoryId, r.AreaId, r.Status });
            entity.HasIndex(r => new { r.DepartmentId, r.Status, r.DueAt });
            entity.HasIndex(r => new { r.AssignedStaffId, r.Status });
            entity.HasIndex(r => new { r.Latitude, r.Longitude });
        });

        // 12. ReportImage Mappings
        modelBuilder.Entity<ReportImage>(entity =>
        {
            entity.HasKey(ri => ri.Id);
            entity.Property(ri => ri.ImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(ri => ri.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(ri => ri.ContentType).HasMaxLength(100).IsRequired();

            entity.HasOne(ri => ri.Report)
                .WithMany(r => r.Images)
                .HasForeignKey(ri => ri.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 13. StatusUpdate Mappings
        modelBuilder.Entity<StatusUpdate>(entity =>
        {
            entity.HasKey(su => su.Id);

            entity.Property(su => su.OldStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(su => su.NewStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(su => su.Report)
                .WithMany(r => r.StatusUpdates)
                .HasForeignKey(su => su.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(su => su.UpdatedByUser)
                .WithMany(u => u.StatusUpdates)
                .HasForeignKey(su => su.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 14. StatusUpdateImage Mappings
        modelBuilder.Entity<StatusUpdateImage>(entity =>
        {
            entity.HasKey(sui => sui.Id);
            entity.Property(sui => sui.ImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(sui => sui.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(sui => sui.ContentType).HasMaxLength(100).IsRequired();

            entity.HasOne(sui => sui.StatusUpdate)
                .WithMany(su => su.Images)
                .HasForeignKey(sui => sui.StatusUpdateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 15. Upvote Mappings
        modelBuilder.Entity<Upvote>(entity =>
        {
            entity.HasKey(up => up.Id);
            entity.HasIndex(up => new { up.ReportId, up.UserId }).IsUnique();

            entity.HasOne(up => up.Report)
                .WithMany(r => r.Upvotes)
                .HasForeignKey(up => up.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(up => up.User)
                .WithMany(u => u.Upvotes)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 16. Comment Mappings
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Content).IsRequired();

            entity.HasOne(c => c.Report)
                .WithMany(r => r.Comments)
                .HasForeignKey(c => c.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 17. AssignmentHistory Mappings
        modelBuilder.Entity<AssignmentHistory>(entity =>
        {
            entity.HasKey(ah => ah.Id);

            entity.Property(ah => ah.AssignmentType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(ah => ah.Report)
                .WithMany(r => r.AssignmentHistories)
                .HasForeignKey(ah => ah.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ah => ah.Department)
                .WithMany(d => d.AssignmentHistories)
                .HasForeignKey(ah => ah.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ah => ah.AssignedStaff)
                .WithMany(u => u.AssignmentHistories)
                .HasForeignKey(ah => ah.AssignedStaffId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ah => ah.AssignedByUser)
                .WithMany(u => u.CreatedAssignments)
                .HasForeignKey(ah => ah.AssignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 18. Notification Mappings
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Title).HasMaxLength(150).IsRequired();
            entity.Property(n => n.Message).IsRequired();
            
            entity.Property(n => n.Type)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(n => n.Report)
                .WithMany(r => r.Notifications)
                .HasForeignKey(n => n.ReportId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });
        });

        // 19. EscalationLog Mappings
        modelBuilder.Entity<EscalationLog>(entity =>
        {
            entity.HasKey(el => el.Id);
            entity.Property(el => el.Reason).IsRequired();

            entity.HasOne(el => el.Report)
                .WithMany(r => r.EscalationLogs)
                .HasForeignKey(el => el.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(el => el.EscalatedByUser)
                .WithMany(u => u.InitiatedEscalations)
                .HasForeignKey(el => el.EscalatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(el => el.EscalatedToUser)
                .WithMany(u => u.ReceivedEscalations)
                .HasForeignKey(el => el.EscalatedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(el => el.EscalatedToDepartment)
                .WithMany(d => d.EscalationLogs)
                .HasForeignKey(el => el.EscalatedToDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 20. AuditLog Mappings
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(al => al.Id);
            entity.Property(al => al.Action).HasMaxLength(100).IsRequired();
            entity.Property(al => al.EntityType).HasMaxLength(50).IsRequired();
            entity.Property(al => al.EntityId).HasMaxLength(50).IsRequired();
            entity.Property(al => al.IpAddress).HasMaxLength(45);

            entity.HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
