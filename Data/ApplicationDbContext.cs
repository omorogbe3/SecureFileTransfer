using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureFileTransfer.Models;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Emit;

namespace SecureFileTransfer.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<FileModel> Files { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure the FileModel entity
            builder.Entity<FileModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UploadDate).IsRequired();
                entity.Property(e => e.IsEncrypted).IsRequired();
                entity.Property(e => e.AccessLevel).IsRequired().HasMaxLength(50);

                // Relationship with ApplicationUser
                entity.HasOne(e => e.Owner)
                      .WithMany(u => u.Files)
                      .HasForeignKey(e => e.OwnerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}