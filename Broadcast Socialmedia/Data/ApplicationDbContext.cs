using Broadcast_Socialmedia.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Security.Cryptography;

namespace Broadcast_Socialmedia.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Broadcast> Broadcasts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Broadcast -> User relationship (one user has many broadcasts)
            modelBuilder.Entity<Broadcast>()
                .HasOne(b => b.User)
                .WithMany(u => u.Broadcasts)
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Restrict);

            // Configure many-to-many relationship for Likes
            modelBuilder.Entity<Broadcast>()
                .HasMany(b => b.LikedBy)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "BroadcastLikes",
                    j => j.HasOne<ApplicationUser>().WithMany().HasForeignKey("UserId"),
                    j => j.HasOne<Broadcast>().WithMany().HasForeignKey("BroadcastId"));

            // Configure self-referencing many-to-many relationship for Following
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.ListeningTo)
                .WithMany(u => u.Followers)
                .UsingEntity<Dictionary<string, object>>(
                    "UserFollows",
                    j => j.HasOne<ApplicationUser>().WithMany().HasForeignKey("FollowingId"),
                    j => j.HasOne<ApplicationUser>().WithMany().HasForeignKey("FollowerId"));
        }
    }
}
