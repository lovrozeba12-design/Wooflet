using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wooflet.Models;

namespace Wooflet.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Dog> Dogs => Set<Dog>();

        public DbSet<WalkerProfile> WalkerProfiles => Set<WalkerProfile>();

        public DbSet<Booking> Bookings => Set<Booking>();

        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Dog>(entity =>
            {
                entity.Property(dog => dog.Name).IsRequired().HasMaxLength(100);
                entity.Property(dog => dog.Breed).HasMaxLength(100);
                entity.Property(dog => dog.Notes).HasMaxLength(2000);

                entity.HasOne(dog => dog.Owner)
                    .WithMany(owner => owner.Dogs)
                    .HasForeignKey(dog => dog.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<WalkerProfile>(entity =>
            {
                entity.HasKey(profile => profile.ApplicationUserId);
                entity.Property(profile => profile.Bio).HasMaxLength(1000);
                entity.Property(profile => profile.PhotoPath).HasMaxLength(500);
                entity.Property(profile => profile.Area).IsRequired().HasMaxLength(120);
                entity.Property(profile => profile.PricePerWalk).HasPrecision(10, 2);

                entity.HasOne(profile => profile.ApplicationUser)
                    .WithOne(user => user.WalkerProfile)
                    .HasForeignKey<WalkerProfile>(profile => profile.ApplicationUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Booking>(entity =>
            {
                entity.HasOne(booking => booking.Owner)
                    .WithMany(owner => owner.OwnerBookings)
                    .HasForeignKey(booking => booking.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(booking => booking.WalkerProfile)
                    .WithMany(profile => profile.Bookings)
                    .HasForeignKey(booking => booking.WalkerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(booking => booking.Dog)
                    .WithMany(dog => dog.Bookings)
                    .HasForeignKey(booking => booking.DogId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_Bookings_Service",
                        "[Service] IN (0, 1, 2, 3)");
                    table.HasCheckConstraint(
                        "CK_Bookings_Status",
                        "[Status] IN (0, 1, 2)");
                });
            });

            builder.Entity<ChatMessage>(entity =>
            {
                entity.Property(message => message.Body).IsRequired().HasMaxLength(2000);
                entity.Property(message => message.CreatedAtUtc).IsRequired();

                entity.HasOne(message => message.Booking)
                    .WithMany(booking => booking.ChatMessages)
                    .HasForeignKey(message => message.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(message => message.Sender)
                    .WithMany(user => user.SentChatMessages)
                    .HasForeignKey(message => message.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(message => new { message.BookingId, message.CreatedAtUtc });
                entity.HasIndex(message => new { message.BookingId, message.SenderId, message.ReadAtUtc });
            });
        }
    }
}
