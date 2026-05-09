namespace Dar_Estate.Models.ViewModels
{
    public class ConversationViewModel
    {
        public string OtherUserId { get; set; } = string.Empty;
        public string OtherUserName { get; set; } = string.Empty;
        public string? OtherUserImage { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public List<Message> Messages { get; set; } = new();
        public string NewMessageText { get; set; } = string.Empty;
    }
}
