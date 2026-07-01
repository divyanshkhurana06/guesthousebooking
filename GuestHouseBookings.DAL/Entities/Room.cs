namespace GuestHouseBookings.DAL.Entities;

public class Room
{
    public int RoomId { get; set; }

    public int GuestHouseId { get; set; }

    public string RoomNumber { get; set; } = "";

    public int Capacity { get; set; }

    public string RoomType { get; set; } = "";

    public string Status { get; set; } = "";

    public decimal PricePerNight { get; set; }

    public GuestHouse? GuestHouse { get; set; }
}