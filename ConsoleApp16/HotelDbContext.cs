using Microsoft.EntityFrameworkCore;

public class HotelDbContext : DbContext
{
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>(e =>
        {
            e.ToTable("Guests", "dbo");
            e.HasKey(g => g.Id);
            e.Property(g => g.Name).IsRequired().HasMaxLength(100);
            e.Property(g => g.Email).HasMaxLength(100);
            e.Property(g => g.Phone).HasMaxLength(20);

            e.HasOne(g => g.Reservation)
             .WithOne(r => r.Guest)
             .HasForeignKey<Reservation>(r => r.GuestId);
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("Rooms", "dbo");
            e.HasKey(r => r.Id);
            e.Property(r => r.RoomNumber).IsRequired();
            e.Property(r => r.Type).IsRequired().HasMaxLength(50);
            e.Property(r => r.Price).HasColumnType("decimal(10,2)");

            e.HasMany(r => r.Reservations)
             .WithOne(res => res.Room)
             .HasForeignKey(res => res.RoomId);
        });

        modelBuilder.Entity<Reservation>(e =>
        {
            e.ToTable("Reservations", "dbo");
            e.HasKey(r => r.Id);
            e.Property(r => r.CheckInDate).IsRequired();
            e.Property(r => r.CheckOutDate).IsRequired();
        });
    }
}

public class Guest
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Reservation? Reservation { get; set; }
}

public class Room
{
    public int Id { get; set; }
    public int RoomNumber { get; set; }
    public string Type { get; set; } = null!;
    public decimal Price { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

public class Reservation
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public Guest Guest { get; set; } = null!;
    public Room Room { get; set; } = null!;
}
