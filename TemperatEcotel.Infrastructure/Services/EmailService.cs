using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendBookingConfirmationAsync(BookingDto booking)
        {
            var subject = $"Booking Confirmed: {booking.BookingNumber} - Temperate Ecotel";
            var body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                    <h2 style='color: #4A90E2;'>Namaste {booking.GuestName}!</h2>
                    <p>Thank you for choosing <strong>Temperate Ecotel</strong> in Thamel, Kathmandu.</p>
                    <p>Your booking has been received and is currently in status: <strong>{booking.Status}</strong>.</p>
                    <hr/>
                    <h3>Booking Summary:</h3>
                    <ul>
                        <li><strong>Booking Number:</strong> {booking.BookingNumber}</li>
                        <li><strong>Check-in:</strong> {booking.CheckInDate:yyyy-MM-dd} (2:00 PM)</li>
                        <li><strong>Check-out:</strong> {booking.CheckOutDate:yyyy-MM-dd} (12:00 PM)</li>
                        <li><strong>Final Amount:</strong> ${booking.FinalAmount:F2} (inclusive of VAT & service charges)</li>
                    </ul>
                    <p>We look forward to welcoming you at Chhusya Galli, Kathmandu 44600!</p>
                    <p style='font-size: 0.8em; color: #888;'>This is an automated receipt.</p>
                </div>";

            await OutputEmailAsync(booking.GuestEmail, subject, body);
        }

        public async Task SendBookingCancellationAsync(BookingDto booking)
        {
            var subject = $"Booking Cancelled: {booking.BookingNumber} - Temperate Ecotel";
            var body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                    <h2>Booking Cancelled</h2>
                    <p>Dear {booking.GuestName},</p>
                    <p>This is to confirm that your booking <strong>{booking.BookingNumber}</strong> has been cancelled.</p>
                    <p>If this was a mistake, or if you want to reschedule your trip to Kathmandu, please visit our website.</p>
                    <p>Best regards,<br/>Reservations Team<br/>Temperate Ecotel, Thamel</p>
                </div>";

            await OutputEmailAsync(booking.GuestEmail, subject, body);
        }

        public async Task SendPaymentReceiptAsync(BookingDto booking, PaymentDto payment)
        {
            var subject = $"Payment Receipt: {booking.BookingNumber} - Temperate Ecotel";
            var body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                    <h2>Payment Received</h2>
                    <p>Dear {booking.GuestName},</p>
                    <p>We have successfully processed your payment of <strong>{payment.Amount} {payment.Currency}</strong> via <strong>{payment.PaymentMethod}</strong>.</p>
                    <p><strong>Transaction ID:</strong> {payment.TransactionId}</p>
                    <p>Your reservation is now fully confirmed. We've generated your QR Invoice which will be available in your booking portal.</p>
                    <hr/>
                    <p>See you soon in Kathmandu!</p>
                </div>";

            await OutputEmailAsync(booking.GuestEmail, subject, body);
        }

        private async Task OutputEmailAsync(string toEmail, string subject, string body)
        {
            // Log to console
            Console.WriteLine($"[EMAIL SENT] To: {toEmail} | Subject: {subject}");

            // Write HTML file to Backend/Emails directory for local testing
            try
            {
                var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Emails");
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var fileName = $"{DateTime.UtcNow.Ticks}_{toEmail.Replace("@", "_").Replace(".", "_")}.html";
                var filePath = Path.Combine(directory, fileName);
                
                await File.WriteAllTextAsync(filePath, $@"
                    <html>
                        <head><title>{subject}</title></head>
                        <body style='background-color:#f4f4f4; padding: 40px;'>
                            <div style='background-color:#ffffff; max-width:600px; margin:0 auto; border-radius:8px; border:1px solid #ddd; overflow:hidden;'>
                                {body}
                            </div>
                        </body>
                    </html>");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write local email file: {ex.Message}");
            }

            // Real SMTP setup could be loaded here if needed
            var smtpHost = _config["Smtp:Host"];
            if (!string.IsNullOrEmpty(smtpHost))
            {
                try
                {
                    using var client = new SmtpClient(smtpHost)
                    {
                        Port = int.Parse(_config["Smtp:Port"] ?? "587"),
                        Credentials = new System.Net.NetworkCredential(_config["Smtp:Username"], _config["Smtp:Password"]),
                        EnableSsl = true
                    };

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_config["Smtp:FromAddress"] ?? "no-reply@ecotel.com", "Temperate Ecotel"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };
                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SMTP sending failed: {ex.Message}");
                }
            }
        }
    }
}
