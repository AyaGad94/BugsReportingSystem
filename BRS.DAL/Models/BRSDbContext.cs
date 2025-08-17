using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Models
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
      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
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
                //entity.Property(e => e.IsExpired)
                //    .HasComputedColumnSql("CASE WHEN [expiry_date] <= SYSDATETIME() THEN 1 ELSE 0 END")
                //    .HasColumnName("is_expired");
              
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
                entity.HasOne(e => e.UserRole)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            });
        }       
    }
}

