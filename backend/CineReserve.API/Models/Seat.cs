namespace CineReserve.API.Models;

public class Seat
{
    public int Id { get; set; }

    public char RowNumber { get; set; }

    public int SeatNumber { get; set; }

    public bool IsVIP { get; set; }
}