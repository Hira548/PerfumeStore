using Microsoft.EntityFrameworkCore;

namespace PerfumeStore.Models
{
    public class PerfumeDbContext : DbContext
    {
        public PerfumeDbContext(DbContextOptions<PerfumeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Perfume> Perfumes { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<AppUser>().Property(u => u.Role).HasDefaultValue("User");

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Perfume)
                .WithMany()
                .HasForeignKey(o => o.PerfumeID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
