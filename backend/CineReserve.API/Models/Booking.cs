namespace CineReserve.API.Models;

public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ShowtimeId { get; set; }

    public string BookingReference { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime BookingDate { get; set; }

    public User User { get; set; }
}