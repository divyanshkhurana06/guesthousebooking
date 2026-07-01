using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public interface IGuestHouseRepository
{
    List<GuestHouse> GetAll();

    GuestHouse? GetById(int id);

    void Add(GuestHouse guestHouse);
}