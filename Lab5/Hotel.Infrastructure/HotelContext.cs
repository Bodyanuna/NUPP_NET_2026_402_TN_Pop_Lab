using Hotel.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure;

public class HotelContext : IdentityDbContext<HotelUser>
{
    public DbSet<RoomModel> Rooms => Set<RoomModel>();
    public DbSet<StandardRoomModel> StandardRooms => Set<StandardRoomModel>();
    public DbSet<SuiteRoomModel> SuiteRooms => Set<SuiteRoomModel>();
    public DbSet<GuestModel> Guests => Set<GuestModel>();
    public DbSet<GuestCardModel> GuestCards => Set<GuestCardModel>();
    public DbSet<BookingModel> Bookings => Set<BookingModel>();
    public DbSet<ServiceModel> Services => Set<ServiceModel>();

    public HotelContext()
    {
    }

    public HotelContext(DbContextOptions<HotelContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=hotel.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table-per-Type (TPT) наслідування
        modelBuilder.Entity<RoomModel>().ToTable("Rooms");
        modelBuilder.Entity<StandardRoomModel>().ToTable("StandardRooms");
        modelBuilder.Entity<SuiteRoomModel>().ToTable("SuiteRooms");

        modelBuilder.Entity<RoomModel>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.ExternalId).IsUnique();
            entity.HasIndex(r => r.Number).IsUnique();
        });

        modelBuilder.Entity<GuestModel>(entity =>
        {
            entity.ToTable("Guests");
            entity.HasKey(g => g.Id);
            entity.HasIndex(g => g.ExternalId).IsUnique();
            entity.Property(g => g.FullName).IsRequired().HasMaxLength(120);
        });

        // Один-до-одного (Guest <-> GuestCard)
        modelBuilder.Entity<GuestCardModel>(entity =>
        {
            entity.ToTable("GuestCards");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CardNumber).IsRequired().HasMaxLength(32);
            entity.HasOne(c => c.Guest)
                .WithOne(g => g.LoyaltyCard)
                .HasForeignKey<GuestCardModel>(c => c.GuestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Один-до-багатьох (Room -> Bookings, Guest -> Bookings)
        modelBuilder.Entity<BookingModel>(entity =>
        {
            entity.ToTable("Bookings");
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => b.ExternalId).IsUnique();
            entity.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Багато-до-багатьох (Booking <-> Service)
        modelBuilder.Entity<ServiceModel>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<BookingModel>()
            .HasMany(b => b.Services)
            .WithMany(s => s.Bookings)
            .UsingEntity(j => j.ToTable("BookingServices"));
    }
}
