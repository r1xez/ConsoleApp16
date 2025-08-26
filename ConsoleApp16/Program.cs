using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using (var db = new HotelDbContext())
        {
            db.Database.EnsureCreated();

            if (!db.Guests.Any())
            {
                var guest1 = new Guest { Name = "John Doe", Email = "john@example.com", Phone = "123456789" };
                var guest2 = new Guest { Name = "Alice Smith", Email = "alice@example.com", Phone = "987654321" };

                var room1 = new Room { RoomNumber = 101, Type = "Single", Price = 500 };
                var room2 = new Room { RoomNumber = 102, Type = "Double", Price = 800 };

                var reservation1 = new Reservation
                {
                    Guest = guest1,
                    Room = room1,
                    CheckInDate = DateTime.Now,
                    CheckOutDate = DateTime.Now.AddDays(3)
                };

                var reservation2 = new Reservation
                {
                    Guest = guest2,
                    Room = room2,
                    CheckInDate = DateTime.Now.AddDays(1),
                    CheckOutDate = DateTime.Now.AddDays(5)
                };

                db.AddRange(guest1, guest2, room1, room2, reservation1, reservation2);
                db.SaveChanges();
            }

            Console.WriteLine("\n=== Guests ===");
            foreach (var guest in db.Guests)
            {
                Console.WriteLine($"{guest.Id}: {guest.Name}, Email: {guest.Email}, Phone: {guest.Phone}");
            }

            Console.WriteLine("\n=== Rooms ===");
            foreach (var room in db.Rooms)
            {
                Console.WriteLine($"{room.Id}: Room {room.RoomNumber}, Type: {room.Type}, Price: {room.Price}");
            }

            Console.WriteLine("\n=== Reservations ===");
            var reservations = db.Reservations
                                 .Include(r => r.Guest)
                                 .Include(r => r.Room);

            foreach (var res in reservations)
            {
                Console.WriteLine($"{res.Id}: Guest {res.Guest.Name} booked Room {res.Room.RoomNumber} " +
                                  $"from {res.CheckInDate.ToShortDateString()} to {res.CheckOutDate.ToShortDateString()}");
            }
        }

        Console.WriteLine("\nDone! Press any key to exit...");
        Console.ReadKey();
    }
}
