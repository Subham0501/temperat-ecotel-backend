using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Application.Interfaces.Services;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IBookingService _bookingService;

        public PaymentService(IUnitOfWork unitOfWork, IConfiguration config, IBookingService bookingService)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _bookingService = bookingService;
            StripeConfiguration.ApiKey = _config["Payment:Stripe:SecretKey"] ?? "sk_test_mock_stripe_key";
        }

        public async Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentRequest request)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");

            // Stripe implementation
            if (request.PaymentMethod.Equals("Stripe", StringComparison.OrdinalIgnoreCase))
            {
                var options = new ChargeCreateOptions
                {
                    Amount = (long)(request.Amount * 100), // Stripe expects cents
                    Currency = request.Currency.ToLower(),
                    Source = request.GatewayToken,
                    Description = $"Booking {booking.BookingNumber} payment",
                };

                var service = new ChargeService();
                Charge charge = await service.CreateAsync(options);

                if (charge.Status == "succeeded")
                {
                    var updatedBooking = await _bookingService.ConfirmBookingPaymentAsync(
                        request.BookingId, 
                        charge.Id, 
                        "Stripe", 
                        request.Amount
                    );

                    return new PaymentDto
                    {
                        BookingId = booking.Id,
                        TransactionId = charge.Id,
                        PaymentMethod = "Stripe",
                        Amount = request.Amount,
                        Currency = request.Currency,
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow
                    };
                }
                else
                {
                    throw new Exception($"Stripe payment failed with status: {charge.Status}");
                }
            }

            throw new NotSupportedException($"Payment method '{request.PaymentMethod}' requires callback verification.");
        }

        public async Task<PaymentDto> VerifyPaymentAsync(PaymentVerificationRequest request)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId);
            if (booking == null) throw new KeyNotFoundException("Booking not found.");

            using var httpClient = new HttpClient();

            if (request.PaymentMethod.Equals("Khalti", StringComparison.OrdinalIgnoreCase))
            {
                // Khalti Epending API V2 Lookup
                var khaltiSecret = _config["Payment:Khalti:SecretKey"] ?? "key_secret_mock_khalti_key";
                var payload = new { pidx = request.TransactionId }; // transaction id acts as pidx
                
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Key {khaltiSecret}");

                // Sandbox vs Live URL
                var url = _config["Payment:Khalti:VerificationUrl"] ?? "https://a.khalti.com/api/v2/epayment/lookup/";
                var response = await httpClient.PostAsync(url, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic? result = JsonConvert.DeserializeObject(responseString);
                    string status = result?.status ?? "";

                    if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        var amtNprStr = result?.total_amount ?? "0";
                        decimal amountNpr = decimal.Parse(amtNprStr.ToString()) / 100m; // Khalti amounts are in paisa

                        await _bookingService.ConfirmBookingPaymentAsync(booking.Id, request.TransactionId, "Khalti", amountNpr);

                        return new PaymentDto
                        {
                            BookingId = booking.Id,
                            TransactionId = request.TransactionId,
                            PaymentMethod = "Khalti",
                            Amount = amountNpr,
                            Currency = "NPR",
                            Status = "Success",
                            CreatedAt = DateTime.UtcNow
                        };
                    }
                }
                
                // Fallback for development/testing if lookup fails (mock logic)
                if (_config["ASPNETCORE_ENVIRONMENT"] == "Development" && request.TransactionId.StartsWith("mock_"))
                {
                    await _bookingService.ConfirmBookingPaymentAsync(booking.Id, request.TransactionId, "Khalti", booking.FinalAmount * 133.5m);
                    return new PaymentDto
                    {
                        BookingId = booking.Id,
                        TransactionId = request.TransactionId,
                        PaymentMethod = "Khalti",
                        Amount = booking.FinalAmount * 133.5m,
                        Currency = "NPR",
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow
                    };
                }

                throw new Exception("Khalti verification failed or was denied.");
            }

            if (request.PaymentMethod.Equals("Esewa", StringComparison.OrdinalIgnoreCase))
            {
                // eSewa EPAY Verification
                // Send GET to eSewa API with amt, scd, pid, rid
                var scd = _config["Payment:Esewa:MerchantCode"] ?? "EPAYTEST";
                var url = _config["Payment:Esewa:VerificationUrl"] ?? "https://uat.esewa.com.np/epay/transrec";
                
                // Query string parameters:
                // amt = booking final amount in NPR
                // scd = Merchant Code
                // pid = BookingNumber
                // rid = eSewa reference ID (passed in TransactionId)
                var amountNpr = booking.FinalAmount * 133.5m; // Convert to NPR
                var verifyUrl = $"{url}?amt={amountNpr:F2}&scd={scd}&pid={booking.BookingNumber}&rid={request.TransactionId}";

                var response = await httpClient.GetAsync(verifyUrl);
                var responseString = await response.Content.ReadAsStringAsync();

                // eSewa returns XML content. In success case, it contains "<response_code>Success</response_code>"
                if (response.IsSuccessStatusCode && responseString.Contains("Success"))
                {
                    await _bookingService.ConfirmBookingPaymentAsync(booking.Id, request.TransactionId, "Esewa", amountNpr);

                    return new PaymentDto
                    {
                        BookingId = booking.Id,
                        TransactionId = request.TransactionId,
                        PaymentMethod = "Esewa",
                        Amount = amountNpr,
                        Currency = "NPR",
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow
                    };
                }

                // Fallback for development/testing (mock logic)
                if (_config["ASPNETCORE_ENVIRONMENT"] == "Development" && request.TransactionId.StartsWith("mock_"))
                {
                    await _bookingService.ConfirmBookingPaymentAsync(booking.Id, request.TransactionId, "Esewa", amountNpr);
                    return new PaymentDto
                    {
                        BookingId = booking.Id,
                        TransactionId = request.TransactionId,
                        PaymentMethod = "Esewa",
                        Amount = amountNpr,
                        Currency = "NPR",
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow
                    };
                }

                throw new Exception("eSewa verification failed or response was invalid.");
            }

            throw new NotSupportedException($"Payment method '{request.PaymentMethod}' is not supported for verification.");
        }
    }
}
