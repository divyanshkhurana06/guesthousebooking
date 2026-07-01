using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GuestHouseBookings.Controllers;

[Authorize]
public class GuestHouseController : Controller
{
    private readonly IGuestHouseService _guestHouseService;
    private readonly IRoomService _roomService;

    public GuestHouseController(
        IGuestHouseService guestHouseService,
        IRoomService roomService)
    {
        _guestHouseService = guestHouseService;
        _roomService = roomService;
    }

    public IActionResult Index()
    {
        var guestHouses = _guestHouseService.GetAll();
        var rooms = _roomService.GetAll();

        ViewBag.RoomStats = rooms
            .GroupBy(r => r.GuestHouseId)
            .ToDictionary(
                g => g.Key,
                g => new GuestHouseRoomStats
                {
                    Total = g.Count(),
                    Available = g.Count(r => r.Status == "Available")
                });

        return View(guestHouses);
    }

    public IActionResult Details(int id)
    {
        var guestHouse = _guestHouseService.GetById(id);

        if (guestHouse == null)
        {
            return NotFound();
        }

        var rooms = _roomService.GetAll()
            .Where(r => r.GuestHouseId == id)
            .ToList();

        ViewBag.TotalRooms = rooms.Count;
        ViewBag.AvailableRooms = rooms.Count(r => r.Status == "Available");

        return View(guestHouse);
    }
}
