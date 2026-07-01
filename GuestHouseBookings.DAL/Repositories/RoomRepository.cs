using GuestHouseBookings.DAL.Data;
using GuestHouseBookings.DAL.Entities;
using Microsoft.EntityFrameworkCore;
namespace GuestHouseBookings.DAL.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;
    public void Add(Room room)
    {
        _context.Rooms.Add(room);

        _context.SaveChanges();
    }
    public RoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Room> GetAll()
    {
        return _context.Rooms
            .Include(r => r.GuestHouse)
            .ToList();    }
    public void Update()
    {
        _context.SaveChanges();
    }
    public Room? GetById(int id)
    {
        return _context.Rooms
            .Include(r => r.GuestHouse)
            .FirstOrDefault(r => r.RoomId == id);
    }

    public void Delete(Room room)
    {
        _context.Rooms.Remove(room);
        _context.SaveChanges();
    }
}