using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.DAL.Entities;
using GuestHouseBookings.DAL.Repositories;

namespace GuestHouseBookings.BLL.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(
        IUserRepository repository)
    {
        _repository = repository;
    }

    public User? Login(
        string email,
        string password)
    {
        return _repository.GetUser(
            email,
            password);
    }
    public void Register(User user)
    {
        _repository.Add(user);
    }
}