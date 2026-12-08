
using KoperasiTentera.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KoperasiTentera.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<OtpVerification> OtpVerifications => Set<OtpVerification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Registration>(entity =>
            {
                entity.ToTable("Registrations");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.ICNumber).HasMaxLength(12).IsRequired();
                entity.Property(x => x.MobileNumber).HasMaxLength(15).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
                entity.HasIndex(x => x.ICNumber);
            });

            modelBuilder.Entity<OtpVerification>(entity =>
            {
                entity.ToTable("OtpVerifications");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Channel).HasConversion<string>().HasMaxLength(20).IsRequired();
                entity.Property(x => x.OtpHash).HasMaxLength(256).IsRequired();
                entity.HasIndex(x => new { x.RegistrationId, x.Channel, x.IsUsed});
                entity.HasIndex(x => x.ExpiresAtUtc);
            });
        }
    }
}
