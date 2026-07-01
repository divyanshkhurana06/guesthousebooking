using GuestHouseBookings.BLL.Models;
using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.BLL.Services;

public static class PricingHelper
{
    public const decimal GstRate = 0.12m;

    public static decimal ResolvePricePerNight(Room room)
    {
        if (room.PricePerNight > 0)
        {
            return room.PricePerNight;
        }

        return room.RoomType.ToLowerInvariant() switch
        {
            "suite" => 2500m,
            "double" => 1500m,
            "single" => 1000m,
            _ => 1200m
        };
    }

    public static BookingPriceSummary Calculate(
        Room room,
        DateTime checkIn,
        DateTime checkOut)
    {
        var nights = (checkOut.Date - checkIn.Date).Days;

        if (nights < 1)
        {
            nights = 1;
        }

        var pricePerNight = ResolvePricePerNight(room);
        var baseAmount = pricePerNight * nights;
        var gstAmount = Math.Round(baseAmount * GstRate, 2);
        var totalAmount = baseAmount + gstAmount;

        return new BookingPriceSummary
        {
            Nights = nights,
            PricePerNight = pricePerNight,
            BaseAmount = baseAmount,
            GstRate = GstRate,
            GstAmount = gstAmount,
            TotalAmount = totalAmount
        };
    }
}
