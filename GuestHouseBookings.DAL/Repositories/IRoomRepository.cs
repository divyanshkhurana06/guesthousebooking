using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public interface IRoomRepository
{
    List<Room> GetAll();

    Room? GetById(int id);

    void Update();

    void Add(Room room);

    void Delete(Room room);
}