using Dar_Estate.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Property configuration
            builder.Entity<Property>(entity =>
            {
                entity.HasIndex(p => p.Status);
                entity.HasIndex(p => p.Location);
                entity.HasIndex(p => p.Price);
                entity.HasIndex(p => p.PropertyType);

                entity.HasOne(p => p.Agent)
                      .WithMany(u => u.Properties)
                      .HasForeignKey(p => p.AgentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // PropertyImage configuration
            builder.Entity<PropertyImage>(entity =>
            {
                entity.HasOne(pi => pi.Property)
                      .WithMany(p => p.Images)
                      .HasForeignKey(pi => pi.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Favorite configuration
            builder.Entity<Favorite>(entity =>
            {
                entity.HasIndex(f => new { f.UserId, f.PropertyId }).IsUnique();

                entity.HasOne(f => f.User)
                      .WithMany(u => u.Favorites)
                      .HasForeignKey(f => f.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Property)
                      .WithMany(p => p.Favorites)
                      .HasForeignKey(f => f.PropertyId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // Message configuration
            builder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(m => m.SenderUserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(m => m.Receiver)
                      .WithMany(u => u.ReceivedMessages)
                      .HasForeignKey(m => m.ReceiverUserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(m => m.Property)
                      .WithMany()
                      .HasForeignKey(m => m.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Booking configuration
            builder.Entity<Booking>(entity =>
            {
                entity.HasOne(b => b.Buyer)
                      .WithMany(u => u.BookingsAsBuyer)
                      .HasForeignKey(b => b.BuyerId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(b => b.Seller)
                      .WithMany(u => u.BookingsAsSeller)
                      .HasForeignKey(b => b.SellerId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(b => b.Property)
                      .WithMany()
                      .HasForeignKey(b => b.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(b => b.Status);
            });

            // Notification configuration
            builder.Entity<Notification>(entity =>
            {
                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(n => n.Status);
                entity.HasIndex(n => n.CreatedAt);
            });
        }
    }
}
