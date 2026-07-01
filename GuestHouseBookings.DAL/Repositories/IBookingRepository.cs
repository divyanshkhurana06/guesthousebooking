using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public interface IBookingRepository
{
    List<Booking> GetAll();
    Booking? GetById(int id);

    void Add(Booking booking);
    void Update();
}