using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.Infrastructure.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly IConfiguration _config;
        private static readonly HttpClient _httpClient = new HttpClient();

        public ChatbotService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<ChatResponse> GetChatbotResponseAsync(ChatRequest request)
        {
            var apiKey = _config["Gemini:ApiKey"];
            var prompt = request.Message;

            // System Information injected as Context
            var systemContext = @"You are 'Ecotel Guide', the helpful AI receptionist for Temperate Ecotel hotel in Thamel, Kathmandu, Nepal.
Hotel Info:
- Location: Chhusya Galli, Kathmandu 44600, Nepal.
- Founder: Soham Shrestha.
- Rooms: Deluxe Suite ($45/night, King Bed, AC, Free Wi-Fi, Balcony, Hot Shower), Standard Room ($30/night, Queen Bed, Free Wi-Fi, Balcony, Hot Shower).
- Amenities: Rooftop Garden Cafe, 24/7 security, Travel Desk (trekking arrangements), Airport Pickup.
- Local Sights Nearby: Garden of Dreams (5 mins walk), Kathmandu Durbar Square (15 mins walk), Swayambhunath Monkey Temple (10 mins taxi).
- Contacts: Phone: +977 974-8284997
Policy:
- Check-in: 14:00 (2:00 PM)
- Check-out: 12:00 PM (Noon)
Be brief, friendly, and recommend specific rooms. If someone wants to book, direct them to use our room search page.";

            if (!string.IsNullOrEmpty(apiKey) && !apiKey.Contains("mock_key"))
            {
                try
                {
                    var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}";
                    var payload = new
                    {
                        contents = new[]
                        {
                            new { role = "user", parts = new[] { new { text = $"{systemContext}\n\nGuest Message: {prompt}" } } }
                        }
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var response = await _httpClient.PostAsync(url, content);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        dynamic? result = JsonConvert.DeserializeObject(responseString);
                        string text = result?.candidates?[0]?.content?.parts?[0]?.text ?? string.Empty;

                        if (!string.IsNullOrEmpty(text))
                        {
                            return new ChatResponse
                            {
                                Message = text.Trim(),
                                SessionId = request.SessionId ?? Guid.NewGuid().ToString(),
                                RecommendedRoomType = text.Contains("Deluxe", StringComparison.OrdinalIgnoreCase) ? "Deluxe Suite" : null
                            };
                        }
                    }
                }
                catch
                {
                    // Fall back to rule-based parser on network/API errors
                }
            }

            // --- Rules-based fallback engine ---
            string reply = "Namaste! Thank you for reaching out to Temperate Ecotel, Thamel. ";
            string lowerPrompt = prompt.ToLower();
            string? recommended = null;

            if (lowerPrompt.Contains("price") || lowerPrompt.Contains("cost") || lowerPrompt.Contains("rate") || lowerPrompt.Contains("how much"))
            {
                reply += "Our room prices start at $30 per night for a Standard Room and $45 per night for our signature Deluxe Suite. Rates are subject to service charge and VAT. You can check availability on our Booking page!";
            }
            else if (lowerPrompt.Contains("deluxe") || lowerPrompt.Contains("suite"))
            {
                reply += "Our Deluxe Suite features a King size bed, Air Conditioning, High-speed Wi-Fi, private balcony, and en-suite bathroom with a hot shower for $45/night.";
                recommended = "Deluxe Suite";
            }
            else if (lowerPrompt.Contains("location") || lowerPrompt.Contains("where") || lowerPrompt.Contains("address") || lowerPrompt.Contains("thamel"))
            {
                reply += "We are located at Chhusya Galli, Kathmandu 44600—easy to reach and close to local restaurants, shops, and city attractions.";
            }
            else if (lowerPrompt.Contains("attraction") || lowerPrompt.Contains("sight") || lowerPrompt.Contains("visit") || lowerPrompt.Contains("monkey temple"))
            {
                reply += "Nearby tourist attractions include the serene Garden of Dreams (5 mins walk), Kathmandu Durbar Square (15 mins walk), and Swayambhunath Stupa (10 mins by taxi). Our Travel Desk can arrange city tours!";
            }
            else if (lowerPrompt.Contains("contact") || lowerPrompt.Contains("phone") || lowerPrompt.Contains("email"))
            {
                reply += "You can call or WhatsApp us at +977 974-8284997. Our founder Soham Shrestha and the team are happy to help!";
            }
            else if (lowerPrompt.Contains("wifi") || lowerPrompt.Contains("internet"))
            {
                reply += "Yes, we provide free high-speed fiber Wi-Fi throughout all rooms and common areas of the hotel.";
            }
            else
            {
                reply += "I'd be glad to help you book a stay at our cozy hotel in Thamel. We offer comfortable rooms, free Wi-Fi, hot showers, and a rooftop garden. Would you like to know more about our Deluxe Suite or Standard rooms?";
            }

            return new ChatResponse
            {
                Message = reply,
                SessionId = request.SessionId ?? Guid.NewGuid().ToString(),
                RecommendedRoomType = recommended
            };
        }
    }
}
