using FitEventTracker.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FitEventTracker.Models;

namespace FitEventTracker.Data;

public class FitEventTrackerDbContext : IdentityDbContext<FitEventTrackerUser>
{
    public FitEventTrackerDbContext(DbContextOptions<FitEventTrackerDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);


        // User&Event - many to many relationship
        builder.Entity<UserEvent>()
            .HasKey(ue => new { ue.UserId, ue.EventId });

        builder.Entity<UserEvent>()
            .HasOne(u => u.User)
            .WithMany(u => u.UserEvents)
            .HasForeignKey(u => u.UserId).IsRequired();

        builder.Entity<UserEvent>()
            .HasOne(e => e.Event)
            .WithMany(e => e.UserEvents)
            .HasForeignKey(e => e.EventId).IsRequired();

        // Owner&Event - many to many relationship
        builder.Entity<OwnerEvent>()
            .HasKey(oe => new { oe.OwnerId, oe.EventId });

        builder.Entity<OwnerEvent>()
            .HasOne(o => o.Owner)
            .WithMany(o => o.OwnerEvents)
            .HasForeignKey(o => o.OwnerId).IsRequired();

        builder.Entity<OwnerEvent>()
            .HasOne(e => e.Event)
            .WithMany(e => e.OwnerEvents)
            .HasForeignKey(e => e.EventId).IsRequired();

    }

    public DbSet<EventsViewModel> EventsViewModel { get; set; }
    public DbSet<UserEvent> UserEvents { get; set; }
    public DbSet<OwnerEvent> OwnerEvents { get; set; }
}
