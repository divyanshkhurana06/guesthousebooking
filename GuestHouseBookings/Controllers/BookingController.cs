using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.BLL.Services;
using GuestHouseBookings.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BookingEntity = GuestHouseBookings.DAL.Entities.Booking;

namespace GuestHouseBookings.Controllers;

[Authorize(Roles = "Employee")]
public class BookingController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IRoomService _roomService;

    public BookingController(
        IBookingService bookingService,
        IRoomService roomService)
    {
        _bookingService = bookingService;
        _roomService = roomService;
    }

    [HttpGet]
    public IActionResult Create(int roomId)
    {
        var room = _roomService.GetById(roomId);

        if (room == null)
        {
            return NotFound();
        }

        if (room.Status != "Available")
        {
            TempData["Error"] = "This room is no longer available.";
            return RedirectToAction("Index", "Room");
        }

        ViewBag.Room = room;
        ViewBag.PricePerNight = PricingHelper.ResolvePricePerNight(room);
        ViewBag.Today = DateTime.Today.ToString("yyyy-MM-dd");

        return View(new BookingEntity { RoomId = roomId });
    }

    [HttpPost]
    public IActionResult Review(BookingEntity booking)
    {
        var room = _roomService.GetById(booking.RoomId);

        if (room == null)
        {
            return NotFound();
        }

        if (room.Status != "Available")
        {
            TempData["Error"] = "This room is no longer available.";
            return RedirectToAction("Index", "Room");
        }

        if (!IsValidDates(booking.CheckInDate, booking.CheckOutDate, out var dateError))
        {
            ModelState.AddModelError("", dateError);
        }

        if (string.IsNullOrWhiteSpace(booking.Purpose))
        {
            ModelState.AddModelError(nameof(booking.Purpose), "Purpose is required.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Room = room;
            ViewBag.PricePerNight = PricingHelper.ResolvePricePerNight(room);
            ViewBag.Today = DateTime.Today.ToString("yyyy-MM-dd");
            return View("Create", booking);
        }

        return View(BuildReviewModel(room, booking));
    }

    [HttpPost]
    public IActionResult Payment(BookingReviewViewModel model)
    {
        var room = _roomService.GetById(model.RoomId);

        if (room == null)
        {
            return NotFound();
        }

        if (room.Status != "Available")
        {
            TempData["Error"] = "This room is no longer available.";
            return RedirectToAction("Index", "Room");
        }

        if (!IsValidDates(model.CheckInDate, model.CheckOutDate, out var dateError))
        {
            ModelState.AddModelError("", dateError);
            return View("Review", model);
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult Confirm(BookingReviewViewModel model)
    {
        var room = _roomService.GetById(model.RoomId);

        if (room == null)
        {
            return NotFound();
        }

        if (room.Status != "Available")
        {
            TempData["Error"] = "This room is no longer available.";
            return RedirectToAction("Index", "Room");
        }

        if (!IsValidDates(model.CheckInDate, model.CheckOutDate, out var dateError))
        {
            ModelState.AddModelError("", dateError);
            return View("Payment", model);
        }

        if (string.IsNullOrWhiteSpace(model.PaymentMethod))
        {
            ModelState.AddModelError(nameof(model.PaymentMethod), "Please select a payment method.");
            return View("Payment", model);
        }

        var userId = int.Parse(User.FindFirst("UserId")!.Value);

        var booking = new BookingEntity
        {
            RoomId = model.RoomId,
            UserId = userId,
            CheckInDate = model.CheckInDate,
            CheckOutDate = model.CheckOutDate,
            Purpose = model.Purpose,
            PaymentMethod = model.PaymentMethod,
            BaseAmount = model.BaseAmount,
            GstAmount = model.GstAmount,
            TotalAmount = model.TotalAmount
        };

        _bookingService.CreateBooking(booking);

        TempData["Success"] =
            $"Room booked successfully. Paid ₹{model.TotalAmount:N2} via {model.PaymentMethod}.";

        return RedirectToAction("MyBookings");
    }

    public IActionResult MyBookings()
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);

        var bookings = _bookingService
            .GetAll()
            .Where(b => b.UserId == userId)
            .ToList();

        return View(bookings);
    }

    private static bool IsValidDates(
        DateTime checkIn,
        DateTime checkOut,
        out string error)
    {
        if (checkIn.Date < DateTime.Today)
        {
            error = "Check-in cannot be before today.";
            return false;
        }

        if (checkOut.Date <= checkIn.Date)
        {
            error = "Check-out must be after check-in.";
            return false;
        }

        error = "";
        return true;
    }

    private static BookingReviewViewModel BuildReviewModel(
        GuestHouseBookings.DAL.Entities.Room room,
        BookingEntity booking)
    {
        var pricing = PricingHelper.Calculate(
            room,
            booking.CheckInDate,
            booking.CheckOutDate);

        return new BookingReviewViewModel
        {
            RoomId = room.RoomId,
            RoomNumber = room.RoomNumber,
            GuestHouseName = room.GuestHouse?.Name ?? "",
            RoomType = room.RoomType,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            Purpose = booking.Purpose,
            Nights = pricing.Nights,
            PricePerNight = pricing.PricePerNight,
            BaseAmount = pricing.BaseAmount,
            GstRate = pricing.GstRate,
            GstAmount = pricing.GstAmount,
            TotalAmount = pricing.TotalAmount
        };
    }
}
