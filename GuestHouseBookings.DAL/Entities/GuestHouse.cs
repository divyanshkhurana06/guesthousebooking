namespace GuestHouseBookings.DAL.Entities;

public class GuestHouse
{
    public int GuestHouseId { get; set; }

    public string Name { get; set; } = "";

    public string Location { get; set; } = "";

    public string FullAddress { get; set; } = "";

    public string Description { get; set; } = "";

    public string CheckInTime { get; set; } = "";

    public string CheckOutTime { get; set; } = "";

    public string Facilities { get; set; } = "";

    public string ContactPhone { get; set; } = "";

    public ICollection<Room> Rooms { get; set; }
        = new List<Room>();
}