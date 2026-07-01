using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public interface IUserRepository
{
    User? GetUser(
        string email,
        string password);
    void Add(User user);
}