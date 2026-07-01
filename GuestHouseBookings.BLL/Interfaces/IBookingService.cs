using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.BLL.Interfaces;

public interface IBookingService
{
    List<Booking> GetAll();

    void CreateBooking(Booking booking);

    void CancelBooking(int id, string reason);
}
