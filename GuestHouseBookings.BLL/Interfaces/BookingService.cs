using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.BLL.Services;
using GuestHouseBookings.DAL.Entities;
using GuestHouseBookings.DAL.Repositories;

namespace GuestHouseBookings.BLL.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;
    private readonly IRoomService _roomService;

    public BookingService(
        IBookingRepository repository,
        IRoomService roomService)
    {
        _repository = repository;
        _roomService = roomService;
    }

    public List<Booking> GetAll()
    {
        return _repository.GetAll();
    }

    public void CreateBooking(Booking booking)
    {
        var room = _roomService.GetById(booking.RoomId);

        if (room == null || room.Status != "Available")
        {
            return;
        }

        var pricing = PricingHelper.Calculate(
            room,
            booking.CheckInDate,
            booking.CheckOutDate);

        booking.BaseAmount = pricing.BaseAmount;
        booking.GstAmount = pricing.GstAmount;
        booking.TotalAmount = pricing.TotalAmount;
        booking.Status = "Booked";

        _repository.Add(booking);

        _roomService.UpdateRoomStatus(booking.RoomId, "Booked");
    }

    public void CancelBooking(int id, string reason)
    {
        var booking = _repository.GetById(id);

        if (booking == null || booking.Status != "Booked")
        {
            return;
        }

        booking.Status = "Cancelled";
        booking.CancelReason = reason;

        _repository.Update();

        _roomService.UpdateRoomStatus(booking.RoomId, "Available");
    }
}
