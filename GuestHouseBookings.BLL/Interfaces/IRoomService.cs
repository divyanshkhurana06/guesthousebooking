using GuestHouseBookings.BLL.Models;
using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.BLL.Interfaces;

public interface IRoomService
{
    List<Room> GetAll();

    Room? GetById(int id);

    void UpdateRoomStatus(int roomId, string status);

    void Add(Room room);

    List<GuestHouseAvailability> GetAvailabilityByGuestHouse();

    bool DeleteRoom(int roomId);
}