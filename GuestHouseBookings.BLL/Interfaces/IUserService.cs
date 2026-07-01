using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.BLL.Interfaces;

public interface IUserService
{
    User? Login(
        string email,
        string password);
    void Register(User user);
}