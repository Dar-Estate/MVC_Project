namespace Dar_Estate.Models.ViewModels
{
    public class ProfileViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsBanned { get; set; }

        // Stats
        public int PropertyCount { get; set; }
        public int FavoriteCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public int BookingCount { get; set; }
    }
}
