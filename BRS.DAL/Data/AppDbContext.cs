using Microsoft.EntityFrameworkCore;
using BRS.DAL.Models;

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
                    entity.Property(e => e.CreatedDate).HasColumnName("CreatedAt");
                    entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedAt");


                });

                modelBuilder.Entity<User>().Ignore(u => u.CreatedBy);
                modelBuilder.Entity<User>().Ignore(u => u.UpdatedBy);

                modelBuilder.Entity<Role>().Ignore(r => r.CreatedDate);
                modelBuilder.Entity<Role>().Ignore(r => r.CreatedBy);


            });

            modelBuilder.Entity<StoryStatus>().HasData(
                new StoryStatus { Id = 1, Name = "New" },
                new StoryStatus { Id = 2, Name = "In Progress" },
                new StoryStatus { Id = 3, Name = "Completed" }
            );

            modelBuilder.Entity<Role>().Property(r => r.UpdatedDate).HasColumnName("UpdatedAt");
            modelBuilder.Entity<Role>().Ignore(r => r.UpdatedBy); 



        }
    }
}
