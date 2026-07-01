namespace GuestHouseBookings.DAL.Entities;

public class Booking
{
    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int RoomId { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public string Purpose { get; set; } = "";

    public string Status { get; set; } = "";

    public string PaymentMethod { get; set; } = "";

    public string CancelReason { get; set; } = "";

    public decimal BaseAmount { get; set; }

    public decimal GstAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public User? User { get; set; }

    public Room? Room { get; set; }
}