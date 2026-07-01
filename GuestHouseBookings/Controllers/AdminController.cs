using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GuestHouseBookings.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IGuestHouseService _guestHouseService;
    private readonly IRoomService _roomService;

    public AdminController(
        IBookingService bookingService,
        IGuestHouseService guestHouseService,
        IRoomService roomService)
    {
        _bookingService = bookingService;
        _guestHouseService = guestHouseService;
        _roomService = roomService;
    }

    public IActionResult Dashboard()
    {
        var bookings = _bookingService.GetAll();

        ViewBag.Booked = bookings.Count(b => b.Status == "Booked");
        ViewBag.Cancelled = bookings.Count(b => b.Status == "Cancelled");
        ViewBag.Availability = _roomService.GetAvailabilityByGuestHouse();

        return View(bookings);
    }

    [HttpGet]
    public IActionResult Cancel(int id)
    {
        var booking = _bookingService.GetAll()
            .FirstOrDefault(b => b.BookingId == id);

        if (booking == null || booking.Status != "Booked")
        {
            return RedirectToAction("Dashboard");
        }

        return View(booking);
    }

    [HttpPost]
    public IActionResult Cancel(int id, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            TempData["Error"] = "Please provide a reason for cancellation.";
            return RedirectToAction("Cancel", new { id });
        }

        _bookingService.CancelBooking(id, reason.Trim());

        TempData["Success"] = "Booking cancelled. The employee will see your reason.";
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public IActionResult CreateGuestHouse()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateGuestHouse(GuestHouse guestHouse)
    {
        _guestHouseService.Add(guestHouse);
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public IActionResult CreateRoom()
    {
        ViewBag.GuestHouses = _guestHouseService.GetAll();
        return View();
    }

    [HttpPost]
    public IActionResult CreateRoom(Room room)
    {
        _roomService.Add(room);
        return RedirectToAction("Rooms");
    }

    public IActionResult Rooms()
    {
        return View(_roomService.GetAll());
    }

    [HttpPost]
    public IActionResult DeleteRoom(int id)
    {
        if (_roomService.DeleteRoom(id))
        {
            TempData["Success"] = "Room removed.";
        }
        else
        {
            TempData["Error"] = "Cannot remove this room. It may be booked or does not exist.";
        }

        return RedirectToAction("Rooms");
    }
}
