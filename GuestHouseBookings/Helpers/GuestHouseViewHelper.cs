using GuestHouseBookings.DAL.Entities;

namespace GuestHouseBookings.Helpers;

public static class GuestHouseViewHelper
{
    public static string DisplayAddress(GuestHouse guestHouse)
    {
        return string.IsNullOrWhiteSpace(guestHouse.FullAddress)
            ? guestHouse.Location
            : guestHouse.FullAddress;
    }

    public static string[] FacilityList(GuestHouse guestHouse)
    {
        if (string.IsNullOrWhiteSpace(guestHouse.Facilities))
        {
            return [];
        }

        return guestHouse.Facilities
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public static string DirectionsUrl(GuestHouse guestHouse)
    {
        var query = Uri.EscapeDataString(DisplayAddress(guestHouse));
        return $"https://www.google.com/maps/dir/?api=1&destination={query}";
    }
}
