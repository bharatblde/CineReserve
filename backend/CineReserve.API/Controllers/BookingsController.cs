using CineReserve.API.Data;
using CineReserve.API.DTOs;
using CineReserve.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> BookSeats(
        BookingRequestDto dto)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        try
        {
            var user =
                await _context.Users.FindAsync(dto.UserId);

            if (user == null)
            {
                return NotFound("User not found");
            }

            decimal totalAmount = 0;

            foreach (var seat in dto.Seats)
            {
                bool alreadyBooked =
                    await _context.TicketDetails
                    .AnyAsync(t =>
                        t.ShowtimeId == dto.ShowtimeId &&
                        t.RowNumber == seat.RowNumber &&
                        t.SeatNumber == seat.SeatNumber);

                if (alreadyBooked)
                {
                    return BadRequest(
                        $"Seat {seat.RowNumber}-{seat.SeatNumber} already booked");
                }

                if (seat.RowNumber >= 'F')
                    totalAmount += 300;
                else
                    totalAmount += 200;
            }

            if (user.CreditBalance < totalAmount)
            {
                return BadRequest(
                    "Insufficient balance");
            }

            user.CreditBalance -= totalAmount;

            var booking = new Booking
            {
                UserId = dto.UserId,
                ShowtimeId = dto.ShowtimeId,
                BookingReference =
                    Guid.NewGuid()
                        .ToString()
                        .Substring(0, 8),

                TotalAmount = totalAmount,

                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            foreach (var seat in dto.Seats)
            {
                _context.TicketDetails.Add(
                    new TicketDetail
                    {
                        BookingId = booking.Id,
                        ShowtimeId = dto.ShowtimeId,
                        RowNumber = seat.RowNumber,
                        SeatNumber = seat.SeatNumber
                    });
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                Message = "Booking Successful",
                BookingReference =
                    booking.BookingReference,
                TotalAmount = totalAmount
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return StatusCode(500,
                ex.Message);
        }
    }
}