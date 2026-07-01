using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.BLL.Interfaces;

public interface IGuestHouseService
{
    List<GuestHouse> GetAll();

    GuestHouse? GetById(int id);

    void Add(GuestHouse guestHouse);
}