using GuestHouseBookings.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace GuestHouseBookings.Controllers;
[Authorize]

public class RoomController : Controller
{
    private readonly IRoomService _roomService;
    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    public IActionResult Index()
    {
        var rooms = _roomService.GetAll();
        ViewBag.Availability = _roomService.GetAvailabilityByGuestHouse();

        return View(rooms);
    }

    [HttpGet]
    public IActionResult Availability()
    {
        var availability = _roomService.GetAvailabilityByGuestHouse();
        var rooms = _roomService.GetAll()
            .Select(r => new
            {
                r.RoomId,
                r.RoomNumber,
                GuestHouse = r.GuestHouse?.Name,
                r.Status
            });

        return Json(new { guestHouses = availability, rooms });
    }

    public IActionResult Details(int id)
    {
        var room = _roomService.GetById(id);

        if (room == null)
        {
            return NotFound();
        }

        return View(room);
    }
}