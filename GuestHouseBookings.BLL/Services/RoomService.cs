using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.BLL.Models;
using GuestHouseBookings.DAL.Entities;
using GuestHouseBookings.DAL.Repositories;

namespace GuestHouseBookings.BLL.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _repository;
    public void Add(Room room)
    {
        _repository.Add(room);
    }

    public RoomService(IRoomRepository repository)
    {
        _repository = repository;
    }

    public List<Room> GetAll()
    {
        return _repository.GetAll();
    }

    public Room? GetById(int id)
    {
        return _repository.GetById(id);
    }
    public void UpdateRoomStatus(
        int roomId,
        string status)
    {
        var room =
            _repository.GetById(roomId);

        if (room == null)
            return;

        room.Status = status;

        _repository.Update();
    }

    public List<GuestHouseAvailability> GetAvailabilityByGuestHouse()
    {
        return _repository.GetAll()
            .GroupBy(r => new
            {
                r.GuestHouseId,
                Name = r.GuestHouse?.Name ?? "Unknown",
                Location = r.GuestHouse?.Location ?? ""
            })
            .Select(g => new GuestHouseAvailability
            {
                GuestHouseId = g.Key.GuestHouseId,
                Name = g.Key.Name,
                Location = g.Key.Location,
                AvailableRooms = g.Count(r => r.Status == "Available"),
                TotalRooms = g.Count()
            })
            .OrderBy(a => a.Name)
            .ToList();
    }

    public bool DeleteRoom(int roomId)
    {
        var room = _repository.GetById(roomId);

        if (room == null || room.Status != "Available")
        {
            return false;
        }

        _repository.Delete(room);
        return true;
    }
}