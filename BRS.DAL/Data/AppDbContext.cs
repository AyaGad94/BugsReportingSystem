using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BRS.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectStatus> ProjectStatuses { get; set; }
        public DbSet<StoryStatus> StoryStatuses { get; set; }
        public DbSet<Story> Stories { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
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
                    entity.Property(e => e.CreatedDate);
                    entity.Property(e => e.UpdatedDate);


                });

               


            });

            modelBuilder.Entity<StoryStatus>().HasData(
                new StoryStatus { Id = 1, Name = "New" },
                new StoryStatus { Id = 2, Name = "In Progress" },
                new StoryStatus { Id = 3, Name = "Completed" }
            );
         
            modelBuilder.Entity<Priority>().HasData(
             new Priority { Id = 1, Name = "High", CreatedDate = new DateTime(2025, 8, 13) },
             new Priority { Id = 2, Name = "Medium", CreatedDate = new DateTime(2025, 8, 13) },
             new Priority { Id = 3, Name = "Low", CreatedDate = new DateTime(2025, 8, 13) }
         );


            modelBuilder.Entity<TaskEntity>(entity =>
            {
                entity.HasOne(t => t.Story)
                      .WithMany()
                      .HasForeignKey(t => t.StoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.User)
                      .WithMany()
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Priority)
                      .WithMany()
                      .HasForeignKey(t => t.PriorityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.ProjectStatus)
                      .WithMany()
                      .HasForeignKey(t => t.ProjectStatusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            //modelBuilder.Entity<ProjectMember>(e =>
            //{
            //    e.HasIndex(pm => new { pm.ProjectId, pm.UserId }).IsUnique();

            //    e.HasOne(pm => pm.Project)
            //        .WithMany(p => p.ProjectMembers)
            //        .HasForeignKey(pm => pm.ProjectId)
            //        .OnDelete(DeleteBehavior.Cascade);

            //    e.HasOne(pm => pm.User)
            //        .WithMany(u => u.ProjectMembers)
            //        .HasForeignKey(pm => pm.UserId)
            //        .OnDelete(DeleteBehavior.Cascade);
            //    e.HasKey(pm => pm.Id);
            //    e.HasOne(pm => pm.Project)
            //     .WithMany()                // or .WithMany(p => p.Members) if you added a nav collection
            //     .HasForeignKey(pm => pm.ProjectId);

            //    e.HasOne(pm => pm.User)
            //     .WithMany()                // or .WithMany(u => u.ProjectMemberships)
            //     .HasForeignKey(pm => pm.UserId);
            //});

            modelBuilder.Entity<ProjectMember>(entity =>
            {
                entity.ToTable("ProjectMembers");
// https://github.com/OlaMuhammadAbdElwanees/BugsReportingSystem/pull/7/conflict?name=BRS.DAL%252FData%252FAppDbContext.cs&ancestor_oid=ded58727b4f674ba1cdc747fe355cbf1e10927eb&base_oid=9d620c2a45ea126b268c616f71ff0bacdfe0058a&head_oid=636a1310ea3bb750ed55524180b759184feebc96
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
            });
            modelBuilder.Entity<Role>().Property(r => r.UpdatedDate);
           
        }
    }
}
