using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.DAL.Models;

namespace BRS.DAL.Data
{
    public class BRSDbContext : DbContext
    {
        public BRSDbContext()
        {
        }
        public BRSDbContext(DbContextOptions<BRSDbContext> options) : base(options)
        {
        }
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public virtual DbSet<Role> Roles { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; } = null!;
        public DbSet<ProjectStatus> ProjectStatuses { get; set; }
        public DbSet<StoryStatus> StoryStatuses { get; set; }
        public DbSet<Story> Stories { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<Taskstatus> TaskStatuses { get; set; }
        public DbSet<TaskHistory> TaskHistories { get; set; }
        public DbSet<BugsSeverity> BugsSeverities { get; set; }
        public DbSet<BugsStatus> BugsStatuses { get; set; }
        public DbSet<Bug> Bugs { get; set; }
        public DbSet<BugHistory> BugHistories { get; set; }
        public DbSet<BugAttachment> BugAttachments { get; set; }
        public DbSet<BugComment> BugComments { get; set; } = null!;
        public DbSet<BugCommentVote> BugCommentVotes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //  MULTITENANCY CONFIG
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("Tenants");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(200);
                entity.Property(t => t.SubscriptionStatus).IsRequired().HasMaxLength(50);
                entity.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(t => t.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Notification>(e =>
            {
                e.ToTable("Notifications");
                e.HasKey(n => n.Id);
                e.Property(n => n.Message).IsRequired();
                e.Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasOne(n => n.User)
                    .WithMany() //  .WithMany(u => u.Notifications) 
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<BugComment>(entity =>
            {
                entity.HasKey(bc => bc.Id);

                entity.HasOne(bc => bc.Bug)
                      .WithMany(b => b.BugComments)
                      .HasForeignKey(bc => bc.BugId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(bc => bc.User)
                      .WithMany(u => u.BugComments)
                      .HasForeignKey(bc => bc.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(450);
                entity.Property(e => e.Token)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnName("token");
                entity.Property(e => e.UserId).IsRequired().HasColumnName("user_id");
                entity.Property(e => e.ExpiryDate)
                    .HasPrecision(0)
                    .HasColumnName("expiry_date");
                entity.Property(e => e.IsUsed).HasColumnName("is_used");
                entity.Property(e => e.IsRevoked).HasColumnName("is_revoked");
                entity.Property(e => e.CreatedDate)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysutcdatetime())")
                    .HasColumnName("created_date");
                entity.Property(e => e.RevokedDate)
                    .HasPrecision(0)
                    .HasColumnName("revoked_date");
                entity.Property(e => e.RevokedBy)
                    .HasMaxLength(500)
                    .HasColumnName("revoked_by");
                entity.Property(e => e.ReplacedByToken)
                    .HasMaxLength(500)
                    .HasColumnName("replaced_by_token");
                entity.Property(e => e.ReasonRevoked)
                    .HasMaxLength(500)
                    .HasColumnName("reason_revoked");
             

                entity.HasOne(e => e.User).WithMany(u => u.RefreshTokens)
                    .HasForeignKey(e => e.UserId)
                    .HasConstraintName("FK_RefreshTokens_Users");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();
                entity.Property(e => e.Id).HasColumnName("user_id");
                entity.Property(e => e.CreatedAt)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysutcdatetime())")
                    .HasColumnName("created_at");
                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .HasColumnName("email");
                entity.Property(e => e.FirstName)
                    .HasMaxLength(50)
                    .HasColumnName("fname");
                entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
                entity.Property(e => e.LastName)
                    .HasMaxLength(50)
                    .HasColumnName("lname");
                entity.Property(e => e.Password)
                    .HasMaxLength(255)
                    .HasColumnName("password");
                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id");
                entity.Property(e => e.UpdatedAt)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysutcdatetime())")
                    .HasColumnName("updated_at");
                entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId);
                entity.HasOne(u => u.Tenant)
                      .WithMany(t => t.Users)
                      .HasForeignKey(u => u.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new User
                    {
                        Id = 1,
                        Email = "admin1@gmail.com",
                        Username = "Admin 1",
                        FirstName = "Admin",
                        LastName = "Admin1",
                        Password = "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=!",
                        RoleId = 1,
                        IsDeleted = false,
                        CreatedAt = new DateTime(2025, 8, 25)
                    });
                entity.HasData(
                    new User
                    {
                        Id = 2,
                        Email = "admin2@gmail.com",
                        Username = "Admin 2",
                        FirstName = "Admin",
                        LastName = "Admin2",
                        Password = "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=",
                        RoleId = 1,
                        IsDeleted = false,
                        CreatedAt = new DateTime(2025, 8, 25)
                    });
                entity.HasData(
                    new User
                    {
                        Id = 3,
                        Email = "admin3@gmail.com",
                        Username = "Admin 3",
                        FirstName = "Admin",
                        LastName = "Admin3",
                        Password = "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=",
                        RoleId = 1,
                        IsDeleted = false,
                        CreatedAt = new DateTime(2025, 8, 25)
                    });
                entity.HasData(
                    new User
                    {
                        Id = 4,
                        Email = "admin4@gmail.com",
                        Username = "Frontend Admin",
                        FirstName = "Admin",
                        LastName = "Admin 4",
                        Password = "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=",
                        RoleId = 1,
                        IsDeleted = false,
                        CreatedAt = new DateTime(2025, 8, 25)
                    });
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            });
           
            modelBuilder.Entity<Story>(entity =>
            {
                entity.ToTable("Stories");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).IsRequired();

                entity.HasOne(e => e.Project)
                      .WithMany(p => p.Stories)
                      .HasForeignKey(e => e.ProjectId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Status)
                      .WithMany()
                      .HasForeignKey(e => e.StatusId)
                      .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<User>()
              .HasKey(u => u.Id);

                modelBuilder.Entity<Role>()
                    .HasKey(r => r.Id);

                modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<User>(entity =>
                {
                    entity.Property(e => e.CreatedAt);
                    entity.Property(e => e.UpdatedAt);
                });
            });

            modelBuilder.Entity<BugCommentVote>(entity =>
            {
                entity.HasKey(v => v.Id);

                entity.HasOne(v => v.BugComment)
                      .WithMany(c => c.Votes)
                      .HasForeignKey(v => v.BugCommentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(v => v.User)
                      .WithMany()
                      .HasForeignKey(v => v.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<BugComment>(entity =>
            {


                entity.HasOne(c => c.Tenant)
                 .WithMany(t => t.BugComments) 
                      .HasForeignKey(c => c.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Votes)
                      .WithOne(v => v.BugComment)
                      .HasForeignKey(v => v.BugCommentId);

                entity.HasOne(p => p.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(p => p.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StoryStatus>().HasData(
                new StoryStatus { Id = 1, Name = "New" },
                new StoryStatus { Id = 2, Name = "In Progress" },
                new StoryStatus { Id = 3, Name = "Completed" });

            modelBuilder.Entity<Priority>().HasData(
             new Priority { Id = 1, Name = "High", CreatedAt = new DateTime(2025, 8, 13) },
             new Priority { Id = 2, Name = "Medium", CreatedAt = new DateTime(2025, 8, 13) },
             new Priority { Id = 3, Name = "Low", CreatedAt = new DateTime(2025, 8, 13) });

            modelBuilder.Entity<ProjectStatus>().HasData(
                new ProjectStatus { Id = 1, Name = "Delivered", CreatedAt = new DateTime(2025, 8, 18) },
                new ProjectStatus { Id = 2, Name = "In Progress", CreatedAt = new DateTime(2025, 8, 18) },
                new ProjectStatus { Id = 3, Name = "Canceled", CreatedAt = new DateTime(2025, 8, 18) }
            );

            // TaskStatuses are seeded in the migration

            // Seed Roles data
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Type = "Admin", Description = "Administrator role with full access", CreatedAt = new DateTime(2025, 8, 18) },
                new Role { Id = 2, Type = "Developer", Description = "Developer role - Standard role", CreatedAt = new DateTime(2025, 8, 18) },
                new Role { Id = 3, Type = "Tester", Description = " Tester role", CreatedAt = new DateTime(2025, 8, 18) }
            );

            modelBuilder.Entity<TaskEntity>(entity =>
            {
                entity.HasIndex(t => new { t.TenantId, t.Title }).IsUnique();
                entity.HasOne(t => t.Tenant)
                      .WithMany(te => te.Tasks)
                      .HasForeignKey(t => t.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.Story)
                      .WithMany(s => s.Tasks) // #AA
                      .HasForeignKey(t => t.StoryId)
                      .OnDelete(DeleteBehavior.Cascade); // #AA
                      //.OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.User)
                      .WithMany()
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Priority)
                      .WithMany()
                      .HasForeignKey(t => t.PriorityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Status)
                      .WithMany()
                      .HasForeignKey(t => t.StatusId)
                      .OnDelete(DeleteBehavior.Restrict);

                //entity.HasOne(t => t.ProjectStatus)
                //      .WithMany()
                //      .HasForeignKey(t => t.ProjectStatusId)
                //      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TaskHistory>(entity =>
            {
                entity.HasOne(th => th.Task)
                      .WithMany()
                      .HasForeignKey(th => th.TaskId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(th => th.OldUser)
                      .WithMany()
                      .HasForeignKey(th => th.OldUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(th => th.NewUser)
                      .WithMany()
                      .HasForeignKey(th => th.NewUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(th => th.ActionByUser)
                      .WithMany()
                      .HasForeignKey(th => th.ActionByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProjectMember>(entity =>
            {
                entity.ToTable("ProjectMembers");
                entity.HasKey(pm => pm.Id);

                entity.HasIndex(pm => new { pm.ProjectId, pm.UserId })
                      .IsUnique();

                entity.HasOne(pm => pm.Project)
                      .WithMany(p => p.ProjectMembers) // ensure Project has a collection property
                      .HasForeignKey(pm => pm.ProjectId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pm => pm.User)
                      .WithMany(u => u.ProjectMembers) // ensure User has a collection property
                      .HasForeignKey(pm => pm.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
               
                //entity.HasOne(pm => pm.CreatedByUser)
                //      .WithMany()
                //      .HasForeignKey(pm => pm.CreatedBy)
                //      .OnDelete(DeleteBehavior.Restrict);

                //entity.HasOne(pm => pm.UpdatedByUser)
                //      .WithMany()
                //      .HasForeignKey(pm => pm.UpdatedBy)
                //      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasIndex(p => new { p.TenantId, p.Name }).IsUnique();
                entity.HasOne(p => p.Tenant)
                      .WithMany(t => t.Projects)
                      .HasForeignKey(p => p.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(p => p.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.UpdatedByUser)
                      .WithMany()
                      .HasForeignKey(p => p.UpdatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });
       
            
            modelBuilder.Entity<BugsSeverity>().HasData(
                new BugsSeverity { Id = 1, Name = "Critical", CreatedAt = DateTime.UtcNow },
                new BugsSeverity { Id = 2, Name = "High", CreatedAt = DateTime.UtcNow },
                new BugsSeverity { Id = 3, Name = "Medium", CreatedAt = DateTime.UtcNow },
                new BugsSeverity { Id = 4, Name = "Low", CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<BugsStatus>().HasData(
                new BugsStatus { Id = 1, Name = "ToDo", CreatedAt = DateTime.UtcNow },
                new BugsStatus { Id = 2, Name = "In Review", CreatedAt = DateTime.UtcNow },
                new BugsStatus { Id = 3, Name = "Done", CreatedAt = DateTime.UtcNow }
            );

            modelBuilder.Entity<Bug>(entity =>
            {

                entity.HasIndex(b => new { b.TenantId, b.Title }).IsUnique();
                entity.HasOne(b => b.Tenant)
                      .WithMany(t => t.Bugs)
                      .HasForeignKey(b => b.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable("Bugs");

                entity.HasOne(b => b.Story)
                    .WithMany(s => s.Bugs)
                    .HasForeignKey(b => b.StoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.ReportedByUser)
                      .WithMany()
                      .HasForeignKey(b => b.ReportedBy)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.AssignedToUser)
                      .WithMany()
                      .HasForeignKey(b => b.AssignedTo)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Status)
                      .WithMany()
                      .HasForeignKey(b => b.StatusId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Severity)
                      .WithMany()
                      .HasForeignKey(b => b.SeverityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Priority)
                      .WithMany()
                      .HasForeignKey(b => b.PriorityId)
                      .OnDelete(DeleteBehavior.Restrict);
                
               entity.Property(b => b.IsDeleted)
                    .HasDefaultValue(false)     
                    .ValueGeneratedNever();     // EF won’t try to auto-update
            });

                 modelBuilder.Entity<BugHistory>()
                .HasOne(b => b.ChangedByUser)
                .WithMany()
                .HasForeignKey(b => b.ChangedBy)   
                .HasConstraintName("FK_BugHistories_Users_ChangedBy");

            modelBuilder.Entity<BugHistory>()
                .HasOne(b => b.CreatedByUser)
                .WithMany()
                .HasForeignKey(b => b.CreatedBy)   
                .HasConstraintName("FK_BugHistories_Users_CreatedBy");
        }


    }
    

    

}