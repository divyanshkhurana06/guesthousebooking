namespace GuestHouseBookings.BLL.Models;

public class BookingPriceSummary
{
    public int Nights { get; set; }

    public decimal PricePerNight { get; set; }

    public decimal BaseAmount { get; set; }

    public decimal GstRate { get; set; }

    public decimal GstAmount { get; set; }

    public decimal TotalAmount { get; set; }
}
