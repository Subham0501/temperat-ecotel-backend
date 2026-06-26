namespace TemperatEcotel.Application.DTOs
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
    }

    public class ChatResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
        public string? RecommendedRoomType { get; set; }
        public bool NeedsHumanSupport { get; set; } = false;
    }
}
