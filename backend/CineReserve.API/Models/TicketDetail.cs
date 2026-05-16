namespace CineReserve.API.Models;

public class TicketDetail
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int ShowtimeId { get; set; }

    public char RowNumber { get; set; }

    public int SeatNumber { get; set; }
}