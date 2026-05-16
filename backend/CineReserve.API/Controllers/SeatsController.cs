using CineReserve.API.Data;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers
{
    [ApiController]

    [Route("api/[controller]")]

    public class SeatsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeatsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{showtimeId}")]
        public async Task<IActionResult>
            GetSoldSeats(int showtimeId)
        {
            var soldSeats =
                await _context.TicketDetails
                .Where(t =>
                    t.ShowtimeId == showtimeId)
                .Select(t => new
                {
                    rowNumber = t.RowNumber,
                    seatNumber = t.SeatNumber
                })
                .ToListAsync();

            return Ok(soldSeats);
        }
    }
}