using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Domain.Entities;

namespace TemperatEcotel.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RefreshTokenAsync(TokenRequest request, string ipAddress);
        Task<bool> RevokeTokenAsync(string token, string ipAddress);
    }

    public interface IRoomService
    {
        Task<RoomDto> GetRoomByIdAsync(Guid id);
        Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
        Task<IEnumerable<RoomDto>> SearchRoomsAsync(RoomSearchRequest request);
        Task<RoomDto> CreateRoomAsync(CreateRoomDto dto);
        Task<RoomDto> UpdateRoomAsync(Guid id, CreateRoomDto dto);
        Task<bool> DeleteRoomAsync(Guid id);
        Task<bool> ToggleRoomStatusAsync(Guid id, string status);
        Task<RoomDto> AddRoomImagesAsync(Guid roomId, IEnumerable<(Stream Stream, string FileName)> files);
        Task<bool> RemoveRoomImageAsync(Guid roomId, Guid imageId);
        Task<bool> SetPrimaryRoomImageAsync(Guid roomId, Guid imageId);
    }

    public interface IBookingService
    {
        Task<BookingDto> CreateBookingAsync(Guid userId, CreateBookingDto dto);
        Task<BookingDto> GetBookingByIdAsync(Guid id);
        Task<BookingDto> GetBookingByNumberAsync(string bookingNumber);
        Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId);
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync();
        Task<BookingDto> ConfirmBookingPaymentAsync(Guid bookingId, string transactionId, string method, decimal amount);
        Task<BookingDto> CancelBookingAsync(Guid id);
    }

    public interface IPaymentService
    {
        Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentRequest request);
        Task<PaymentDto> VerifyPaymentAsync(PaymentVerificationRequest request);
    }

    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(BookingDto booking);
        Task SendBookingCancellationAsync(BookingDto booking);
        Task SendPaymentReceiptAsync(BookingDto booking, PaymentDto payment);
    }

    public interface IChatbotService
    {
        Task<ChatResponse> GetChatbotResponseAsync(ChatRequest request);
    }

    public interface IInvoiceService
    {
        Task<byte[]> GenerateInvoicePdfAsync(BookingDto booking);
        bool VerifyInvoiceQr(string qrToken);
    }

    public interface IAnalyticsService
    {
        Task<DashboardAnalyticsDto> GetDashboardAnalyticsAsync();
    }
}
