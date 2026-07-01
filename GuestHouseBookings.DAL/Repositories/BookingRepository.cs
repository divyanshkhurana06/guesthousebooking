using GuestHouseBookings.DAL.Data;
using GuestHouseBookings.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuestHouseBookings.DAL.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Booking> GetAll()
    {
        return _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .ThenInclude(r => r!.GuestHouse)
            .ToList();
    }

    public void Add(Booking booking)
    {
        _context.Bookings.Add(booking);

        _context.SaveChanges();
    }
    public Booking? GetById(int id)
    {
        return _context.Bookings
            .FirstOrDefault(b =>
                b.BookingId == id);
    }
    public void Update()
    {
        _context.SaveChanges();
    }
}