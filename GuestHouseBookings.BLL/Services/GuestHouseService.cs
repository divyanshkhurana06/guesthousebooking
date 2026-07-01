using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.DAL.Entities;
using GuestHouseBookings.DAL.Repositories;

namespace GuestHouseBookings.BLL.Services;

public class GuestHouseService : IGuestHouseService
{
    private readonly IGuestHouseRepository _repository;
    public GuestHouseService(
        IGuestHouseRepository repository)
    {
        _repository = repository;
    }

    public List<GuestHouse> GetAll()
    {
        return _repository.GetAll();
    }
    public GuestHouse? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public void Add(GuestHouse guestHouse)
    {
        _repository.Add(guestHouse);
    }
}