using GuestHouseBookings.DAL.Data;
using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public User? GetUser(
        string email,
        string password)
    {
        return _context.Users
            .FirstOrDefault(u =>
                u.Email == email &&
                u.Password == password);
    }
    public void Add(User user)
    {
        _context.Users.Add(user);

        _context.SaveChanges();
    }
}