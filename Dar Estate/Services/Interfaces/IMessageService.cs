using Dar_Estate.Models;

namespace Dar_Estate.Services.Interfaces
{
    public interface IMessageService
    {
        Task SendMessageAsync(string senderId, string receiverId, int propertyId, string content);
        Task<List<dynamic>> GetInboxConversationsAsync(string userId);
        Task<List<Message>> GetConversationAsync(string userId, string otherUserId, int propertyId);
        Task MarkAsReadAsync(string userId, string otherUserId, int propertyId);
        Task<int> GetUnreadCountAsync(string userId);
    }
}
