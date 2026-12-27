using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    // Users, Roles... doagjaat od IdentityDbContext

    public DbSet<Listing> Listings { get; set; }
    public DbSet<ListingImage> ListingImages { get; set; }
    public DbSet<ListingInterest> ListingInterests { get; set; }
    public DbSet<RoommateProfile> RoommateProfiles { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationParticipant> ConversationParticipants { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<SavedSearch> SavedSearches { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Review: dva nadvoreshni kluca kon User (avtorot i ocenetiot korisnik)
        builder.Entity<Review>(e =>
        {
            e.HasOne(r => r.Reviewer)
                .WithMany(u => u.GivenReviews)
                .HasForeignKey(r => r.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.ReviewedUser)
                .WithMany(u => u.ReceivedReviews)
                .HasForeignKey(r => r.ReviewedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "\"Rating\" >= 1 AND \"Rating\" <= 5"));
        });

        // Payment: i toj sto plakja i prima odat kon User
        builder.Entity<Payment>(e =>
        {
            e.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Receiver)
                .WithMany()
                .HasForeignKey(p => p.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Eden korisnik moze da cuva samo ednash eden razgovor
        builder.Entity<ConversationParticipant>(e =>
        {
            e.HasIndex(p => new { p.ConversationId, p.UserId }).IsUnique();
        });

        // Eden korisnik ima maks eden RoommateProfile
        builder.Entity<RoommateProfile>(e =>
        {
            e.HasOne(p => p.User)
                .WithOne(u => u.RoommateProfile)
                .HasForeignKey<RoommateProfile>(p => p.UserId);

            e.HasIndex(p => p.UserId).IsUnique();
        });
    }
}
