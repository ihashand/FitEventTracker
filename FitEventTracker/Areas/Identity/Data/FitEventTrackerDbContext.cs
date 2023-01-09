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
            .HasForeignKey(u => u.UserId);

        builder.Entity<UserEvent>()
            .HasOne(e => e.Event)
            .WithMany(e => e.UserEvents)
            .HasForeignKey(e => e.EventId);
        
        // Owner&Event - many to many relationship
    }

    public DbSet<EventsViewModel> EventsViewModel { get; set; }
    public DbSet<UserEvent> UserEvents { get; set; }
}
