using GuestHouseBookings.DAL.Data;
using GuestHouseBookings.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuestHouseBookings.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User
                {
                    EmployeeId = "PG001",
                    Name = "Admin User",
                    Email = "admin@powergrid.in",
                    Password = "admin123",
                    Role = "Admin"
                },
                new User
                {
                    EmployeeId = "PG002",
                    Name = "Demo Employee",
                    Email = "employee@powergrid.in",
                    Password = "employee123",
                    Role = "Employee"
                });

            db.SaveChanges();
        }

        if (!db.GuestHouses.Any())
        {
            var delhi = new GuestHouse
            {
                Name = "Delhi Corporate Guest House",
                Location = "New Delhi, Delhi",
                FullAddress = "Bijli Sadan, Patparganj, New Delhi, Delhi 110092",
                Description = "Guest house near corporate headquarters with 24-hour reception and dining.",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Dining hall, Parking, Wi-Fi, Laundry",
                ContactPhone = "011-2436-xxxx"
            };

            var mumbai = new GuestHouse
            {
                Name = "Mumbai Regional Guest House",
                Location = "Bandra, Mumbai",
                FullAddress = "Bandra Kurla Complex, Bandra East, Mumbai, Maharashtra 400051",
                Description = "Regional accommodation for visiting officials and project teams.",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Canteen, Parking, Wi-Fi",
                ContactPhone = "022-2659-xxxx"
            };

            var bangalore = new GuestHouse
            {
                Name = "Bangalore Tech Campus Guest House",
                Location = "Whitefield, Bengaluru",
                FullAddress = "KIADB Whitefield Industrial Area, Whitefield, Bengaluru, Karnataka 560066",
                Description = "Campus guest house for training visits and inter-region transfers.",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Dining, Parking, Wi-Fi, Conference room",
                ContactPhone = "080-4019-xxxx"
            };

            db.GuestHouses.AddRange(delhi, mumbai, bangalore);
            db.SaveChanges();

            db.Rooms.AddRange(
                new Room { GuestHouseId = delhi.GuestHouseId, RoomNumber = "101", Capacity = 1, RoomType = "Single", Status = "Available", PricePerNight = 1000 },
                new Room { GuestHouseId = delhi.GuestHouseId, RoomNumber = "102", Capacity = 2, RoomType = "Double", Status = "Available", PricePerNight = 1500 },
                new Room { GuestHouseId = delhi.GuestHouseId, RoomNumber = "201", Capacity = 2, RoomType = "Suite", Status = "Available", PricePerNight = 2500 },
                new Room { GuestHouseId = mumbai.GuestHouseId, RoomNumber = "A-01", Capacity = 1, RoomType = "Single", Status = "Available", PricePerNight = 1200 },
                new Room { GuestHouseId = mumbai.GuestHouseId, RoomNumber = "A-02", Capacity = 2, RoomType = "Double", Status = "Available", PricePerNight = 1800 },
                new Room { GuestHouseId = bangalore.GuestHouseId, RoomNumber = "B-10", Capacity = 1, RoomType = "Single", Status = "Available", PricePerNight = 1100 },
                new Room { GuestHouseId = bangalore.GuestHouseId, RoomNumber = "B-11", Capacity = 2, RoomType = "Double", Status = "Booked", PricePerNight = 1600 });

            db.SaveChanges();
        }

        BackfillGuestHouseDetails(db);
    }

    private static void BackfillGuestHouseDetails(ApplicationDbContext db)
    {
        var defaults = new Dictionary<string, GuestHouse>
        {
            ["Delhi Corporate Guest House"] = new()
            {
                FullAddress = "Bijli Sadan, Patparganj, New Delhi, Delhi 110092",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Dining hall, Parking, Wi-Fi, Laundry",
                ContactPhone = "011-2436-xxxx"
            },
            ["Mumbai Regional Guest House"] = new()
            {
                FullAddress = "Bandra Kurla Complex, Bandra East, Mumbai, Maharashtra 400051",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Canteen, Parking, Wi-Fi",
                ContactPhone = "022-2659-xxxx"
            },
            ["Bangalore Tech Campus Guest House"] = new()
            {
                FullAddress = "KIADB Whitefield Industrial Area, Whitefield, Bengaluru, Karnataka 560066",
                CheckInTime = "2:00 PM",
                CheckOutTime = "11:00 AM",
                Facilities = "Reception desk, Dining, Parking, Wi-Fi, Conference room",
                ContactPhone = "080-4019-xxxx"
            }
        };

        foreach (var guestHouse in db.GuestHouses.Where(g => string.IsNullOrWhiteSpace(g.Facilities)))
        {
            if (!defaults.TryGetValue(guestHouse.Name, out var data))
            {
                continue;
            }

            guestHouse.FullAddress = data.FullAddress;
            guestHouse.CheckInTime = data.CheckInTime;
            guestHouse.CheckOutTime = data.CheckOutTime;
            guestHouse.Facilities = data.Facilities;
            guestHouse.ContactPhone = data.ContactPhone;
        }

        db.SaveChanges();
    }
}
