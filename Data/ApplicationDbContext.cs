using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Obowiązkowe wywołanie konfiguracji tabel Identity
        base.OnModelCreating(builder);

        builder.Entity<Service>()
            .Property(s => s.Price)
            .HasColumnType("decimal(10,2)");
        
        // Zablokowanie kaskadowego usuwania rezerwacji przy próie usunięcia usługi
        builder.Entity<Reservation>()
            .HasOne(r => r.Service)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Uusnięcie terminu z grafiku zeruje tylko TimeSlotId, nie kasuje historii rezerwacji
        builder.Entity<Reservation>()
            .HasOne(r => r.TimeSlot)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TimeSlotId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}