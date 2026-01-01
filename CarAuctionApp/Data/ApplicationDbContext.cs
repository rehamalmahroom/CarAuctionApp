using CarAuctionApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarAuctionApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Messages> Messages { get; set; }
        public DbSet<Seller> Seller { get; set; }
        public DbSet<Buyer> Buyer { get; set; }
        public DbSet<Item> Item { get; set; }
        public DbSet<Bidding> Bidding { get; set; }

        // ⭐⭐ هذا الجزء المهم جداً ⭐⭐
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Buyer ↔ AspNetUsers
            builder.Entity<Buyer>()
                .HasOne(b => b.User)
                .WithOne()
                .HasForeignKey<Buyer>(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seller ↔ AspNetUsers
            builder.Entity<Seller>()
                .HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Seller>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
