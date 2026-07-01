using System.ComponentModel.DataAnnotations;

namespace GuestHouseBookings.Models;

public class BookingReviewViewModel
{
    public int RoomId { get; set; }

    public string RoomNumber { get; set; } = "";

    public string GuestHouseName { get; set; } = "";

    public string RoomType { get; set; } = "";

    [Required]
    [DataType(DataType.Date)]
    public DateTime CheckInDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime CheckOutDate { get; set; }

    [Required]
    [StringLength(200)]
    public string Purpose { get; set; } = "";

    public int Nights { get; set; }

    public decimal PricePerNight { get; set; }

    public decimal BaseAmount { get; set; }

    public decimal GstRate { get; set; }

    public decimal GstAmount { get; set; }

    public decimal TotalAmount { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "";
}
