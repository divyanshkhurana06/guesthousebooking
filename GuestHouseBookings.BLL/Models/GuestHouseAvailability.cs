namespace GuestHouseBookings.BLL.Models;

public class GuestHouseAvailability
{
    public int GuestHouseId { get; set; }

    public string Name { get; set; } = "";

    public string Location { get; set; } = "";

    public int AvailableRooms { get; set; }

    public int TotalRooms { get; set; }
}
