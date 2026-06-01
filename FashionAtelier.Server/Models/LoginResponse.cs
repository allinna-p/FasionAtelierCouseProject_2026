namespace FashionAtelier.Server.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public int UserId { get; set; }
        public string Role { get; set; } = string.Empty;

        public int? ClientId { get; set; }
        public int? TailorId { get; set; }
    }
}