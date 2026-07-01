using GuestHouseBookings.DAL.Data;
using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public class GuestHouseRepository : IGuestHouseRepository
{
    private readonly ApplicationDbContext _context;

    public GuestHouseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<GuestHouse> GetAll()
    {
        return _context.GuestHouses.ToList();
    }

    public GuestHouse? GetById(int id)
    {
        return _context.GuestHouses
            .FirstOrDefault(g => g.GuestHouseId == id);
    }

    public void Add(GuestHouse guestHouse)
    {
        _context.GuestHouses.Add(guestHouse);

        _context.SaveChanges();
    }
}