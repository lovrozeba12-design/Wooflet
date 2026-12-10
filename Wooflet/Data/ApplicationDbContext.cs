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
        }
    }
}
