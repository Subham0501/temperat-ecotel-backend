using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Application.Interfaces.Services;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public BookingService(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        public async Task<BookingDto> CreateBookingAsync(Guid userId, CreateBookingDto dto)
        {
            if (dto.CheckInDate >= dto.CheckOutDate)
            {
                throw new ArgumentException("Check-out date must be after check-in date.");
            }

            var rooms = new List<Room>();
            foreach (var roomId in dto.RoomIds)
            {
                var room = await _unitOfWork.Rooms.GetByIdAsync(roomId);
                if (room == null || room.Status != RoomStatus.Active)
                {
                    throw new KeyNotFoundException($"Room with ID {roomId} is not active or does not exist.");
                }

                // Check vacancy (no overlap with Confirmed or CheckedIn bookings)
                var isAvailable = await _unitOfWork.Rooms.IsRoomAvailableAsync(roomId, dto.CheckInDate, dto.CheckOutDate);
                if (!isAvailable)
                {
                    throw new InvalidOperationException($"Room {room.RoomNumber} is already booked or blocked for the selected dates.");
                }

                rooms.Add(room);
            }

            // Calculate Base Price and Seasonal Price Day-by-Day
            decimal subtotal = 0;
            var totalNights = (dto.CheckOutDate - dto.CheckInDate).Days;
            
            // Load seasonal rates that overlap the stay
            var seasonalPrices = await _unitOfWork.SeasonalPrices.GetActiveSeasonalPricesAsync(dto.CheckInDate, dto.CheckOutDate);

            foreach (var room in rooms)
            {
                for (int i = 0; i < totalNights; i++)
                {
                    var nightDate = dto.CheckInDate.AddDays(i);
                    var priceForNight = room.DiscountPrice ?? room.BasePricePerNight;

                    // 1. Apply Seasonal Adjustments
                    var applicableSeasonal = seasonalPrices
                        .Where(sp => (sp.RoomId == null || sp.RoomId == room.Id) && 
                                     nightDate >= sp.StartDate && nightDate <= sp.EndDate)
                        .OrderByDescending(sp => sp.PriceMultiplier) // Apply highest rate first
                        .FirstOrDefault();

                    if (applicableSeasonal != null)
                    {
                        if (applicableSeasonal.FixedPrice.HasValue)
                        {
                            priceForNight = applicableSeasonal.FixedPrice.Value;
                        }
                        else
                        {
                            priceForNight *= applicableSeasonal.PriceMultiplier;
                        }
                    }
                    else
                    {
                        // 2. Weekend Surcharge (+10% on Friday/Saturday)
                        if (nightDate.DayOfWeek == DayOfWeek.Friday || nightDate.DayOfWeek == DayOfWeek.Saturday)
                        {
                            priceForNight *= 1.10m;
                        }
                    }

                    subtotal += priceForNight;
                }
            }

            // Calculate Discounts
            decimal discountAmount = 0;

            // Coupon Discount
            if (!string.IsNullOrWhiteSpace(dto.CouponCode))
            {
                var coupon = await _unitOfWork.Coupons.GetByCodeAsync(dto.CouponCode);
                if (coupon != null && coupon.IsValid(subtotal))
                {
                    if (coupon.DiscountType.Equals("Percentage", StringComparison.OrdinalIgnoreCase))
                    {
                        discountAmount += subtotal * (coupon.DiscountValue / 100m);
                    }
                    else // FixedAmount
                    {
                        discountAmount += coupon.DiscountValue;
                    }
                    coupon.UsesCount++;
                    _unitOfWork.Coupons.Update(coupon);
                }
            }

            // Loyalty Points Discount
            var loyalty = await _unitOfWork.LoyaltyAccounts.FindAsync(l => l.UserId == userId);
            var loyaltyAccount = loyalty.FirstOrDefault();
            if (dto.UseLoyaltyPoints && loyaltyAccount != null && loyaltyAccount.PointsBalance > 0)
            {
                // Let's say 1 point = 0.5 USD (or equivalent NPR 60, but let's base it on amount)
                // Deduct up to the remaining balance or maximum booking cost
                decimal maxPointDiscount = loyaltyAccount.PointsBalance * 0.10m; // 1 point = 0.10 currency unit
                decimal remainingToPay = subtotal - discountAmount;
                decimal appliedPointDiscount = Math.Min(maxPointDiscount, remainingToPay);

                discountAmount += appliedPointDiscount;
                int pointsUsed = (int)Math.Ceiling(appliedPointDiscount / 0.10m);
                loyaltyAccount.PointsBalance -= pointsUsed;
                _unitOfWork.LoyaltyAccounts.Update(loyaltyAccount);
            }

            decimal discountedAmount = Math.Max(0, subtotal - discountAmount);

            // Calculate taxes in Nepal:
            // Service Charge = 10%
            // VAT = 13% of (subtotal + service charge)
            decimal serviceCharge = discountedAmount * 0.10m;
            decimal taxAmount = (discountedAmount + serviceCharge) * 0.13m;
            decimal finalAmount = discountedAmount + serviceCharge + taxAmount;

            var booking = new Booking
            {
                BookingNumber = "TE-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999),
                UserId = userId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                GuestName = dto.GuestName,
                GuestEmail = dto.GuestEmail,
                GuestPhone = dto.GuestPhone,
                TotalAmount = subtotal,
                DiscountAmount = discountAmount,
                ServiceCharge = serviceCharge,
                TaxAmount = taxAmount,
                FinalAmount = finalAmount,
                Status = BookingStatus.Pending,
                CouponCode = dto.CouponCode
            };

            foreach (var room in rooms)
            {
                booking.BookingItems.Add(new BookingItem
                {
                    BookingId = booking.Id,
                    RoomId = room.Id,
                    PricePerNight = room.DiscountPrice ?? room.BasePricePerNight
                });
            }

            await _unitOfWork.Bookings.AddAsync(booking);
            await _unitOfWork.CompleteAsync();

            var resultDto = MapToDto(booking);
            
            // Fire async confirmation mail (runs in background or inline)
            try
            {
                await _emailService.SendBookingConfirmationAsync(resultDto);
            }
            catch
            {
                // Suppress background email trigger failure to prevent booking rollback
            }

            return resultDto;
        }

        public async Task<BookingDto> GetBookingByIdAsync(Guid id)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");
            return MapToDto(booking);
        }

        public async Task<BookingDto> GetBookingByNumberAsync(string bookingNumber)
        {
            var booking = await _unitOfWork.Bookings.GetBookingByNumberAsync(bookingNumber);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");
            return MapToDto(booking);
        }

        public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByUserIdAsync(userId);
            return bookings.Select(MapToDto);
        }

        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _unitOfWork.Bookings.GetAllAsync();
            var dtos = new List<BookingDto>();
            foreach (var b in bookings)
            {
                var full = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(b.Id);
                if (full != null) dtos.Add(MapToDto(full));
            }
            return dtos;
        }

        public async Task<BookingDto> ConfirmBookingPaymentAsync(Guid bookingId, string transactionId, string method, decimal amount)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(bookingId);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");

            booking.Status = BookingStatus.Confirmed;

            Enum.TryParse<PaymentMethod>(method, true, out var payMethod);

            booking.Payments.Add(new Payment
            {
                BookingId = booking.Id,
                TransactionId = transactionId,
                PaymentMethod = payMethod,
                Amount = amount,
                Currency = method.Equals("Stripe", StringComparison.OrdinalIgnoreCase) ? "USD" : "NPR",
                Status = PaymentStatus.Success,
                RawResponse = "{\"status\":\"completed\",\"tx_id\":\"" + transactionId + "\"}"
            });

            // Credit Loyalty Points: Earn 1 point per 10 USD (or equivalent NPR 1300) spent
            var loyalty = await _unitOfWork.LoyaltyAccounts.FindAsync(l => l.UserId == booking.UserId);
            var loyaltyAccount = loyalty.FirstOrDefault();
            if (loyaltyAccount != null)
            {
                decimal usdSpent = method.Equals("Stripe", StringComparison.OrdinalIgnoreCase) ? amount : amount / 133.5m;
                int pointsEarned = (int)(usdSpent / 10m);
                loyaltyAccount.PointsBalance += pointsEarned;
                
                // Update loyalty tiers
                if (loyaltyAccount.PointsBalance >= 1000) loyaltyAccount.Tier = "Platinum";
                else if (loyaltyAccount.PointsBalance >= 500) loyaltyAccount.Tier = "Gold";
                else if (loyaltyAccount.PointsBalance >= 200) loyaltyAccount.Tier = "Silver";

                _unitOfWork.LoyaltyAccounts.Update(loyaltyAccount);
            }

            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.CompleteAsync();

            var result = MapToDto(booking);
            return result;
        }

        public async Task<BookingDto> CancelBookingAsync(Guid id)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");

            booking.Status = BookingStatus.Cancelled;
            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.CompleteAsync();

            var result = MapToDto(booking);
            try
            {
                await _emailService.SendBookingCancellationAsync(result);
            }
            catch
            {
                // Suppress email trigger failure
            }
            return result;
        }

        private BookingDto MapToDto(Booking booking)
        {
            var items = new List<BookingItemDto>();
            if (booking.BookingItems != null)
            {
                foreach (var item in booking.BookingItems)
                {
                    items.Add(new BookingItemDto
                    {
                        Id = item.Id,
                        RoomId = item.RoomId,
                        RoomNumber = item.Room?.RoomNumber ?? string.Empty,
                        RoomType = item.Room?.RoomType ?? string.Empty,
                        PricePerNight = item.PricePerNight
                    });
                }
            }

            var payments = new List<PaymentDto>();
            if (booking.Payments != null)
            {
                foreach (var pay in booking.Payments)
                {
                    payments.Add(new PaymentDto
                    {
                        Id = pay.Id,
                        BookingId = pay.BookingId,
                        TransactionId = pay.TransactionId,
                        PaymentMethod = pay.PaymentMethod.ToString(),
                        Amount = pay.Amount,
                        Currency = pay.Currency,
                        Status = pay.Status.ToString(),
                        CreatedAt = pay.CreatedAt
                    });
                }
            }

            return new BookingDto
            {
                Id = booking.Id,
                BookingNumber = booking.BookingNumber,
                UserId = booking.UserId,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                GuestName = booking.GuestName,
                GuestEmail = booking.GuestEmail,
                GuestPhone = booking.GuestPhone,
                TotalAmount = booking.TotalAmount,
                TaxAmount = booking.TaxAmount,
                ServiceCharge = booking.ServiceCharge,
                DiscountAmount = booking.DiscountAmount,
                FinalAmount = booking.FinalAmount,
                Status = booking.Status.ToString(),
                CouponCode = booking.CouponCode,
                CreatedAt = booking.CreatedAt,
                Items = items,
                Payments = payments
            };
        }
    }
}
