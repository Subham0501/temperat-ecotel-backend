using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IInvoiceService _invoiceService;

        public BookingsController(IBookingService bookingService, IInvoiceService invoiceService)
        {
            _bookingService = bookingService;
            _invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            {
                return Unauthorized(new { Message = "User ID claim is missing or invalid." });
            }

            try
            {
                var result = await _bookingService.CreateBookingAsync(userId, dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _bookingService.GetBookingByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Booking not found." });
            }
        }

        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            {
                return Unauthorized(new { Message = "Unauthorized." });
            }

            var result = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBookings()
        {
            var result = await _bookingService.GetAllBookingsAsync();
            return Ok(result);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                var result = await _bookingService.CancelBookingAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Booking not found." });
            }
        }

        [HttpGet("verify/{number}")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyBooking(string number)
        {
            try
            {
                var booking = await _bookingService.GetBookingByNumberAsync(number);
                return Ok(new
                {
                    Verified = true,
                    BookingNumber = booking.BookingNumber,
                    GuestName = booking.GuestName,
                    Status = booking.Status,
                    CheckInDate = booking.CheckInDate,
                    CheckOutDate = booking.CheckOutDate,
                    AmountPaid = booking.FinalAmount
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Verified = false, Message = "Booking invalid or doesn't exist." });
            }
        }

        [HttpGet("{id}/invoice")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadInvoice(Guid id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                var htmlBytes = await _invoiceService.GenerateInvoicePdfAsync(booking);
                
                // Return as HTML page for quick viewing and printing
                return File(htmlBytes, "text/html", $"Invoice_{booking.BookingNumber}.html");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
