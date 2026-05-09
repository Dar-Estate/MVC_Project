using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;

        public MessageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessageAsync(string senderId, string receiverId, int propertyId, string content)
        {
            var message = new Message
            {
                SenderUserId = senderId,
                ReceiverUserId = receiverId,
                PropertyId = propertyId,
                Content = content,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<List<dynamic>> GetInboxConversationsAsync(string userId)
        {
            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Property)
                .Where(m => m.SenderUserId == userId || m.ReceiverUserId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            // Group by the "other" user and property
            var conversations = messages
                .GroupBy(m => new { 
                    OtherUser = m.SenderUserId == userId ? m.Receiver : m.Sender,
                    Property = m.Property 
                })
                .Select(g => (dynamic)new {
                    OtherUser = g.Key.OtherUser,
                    Property = g.Key.Property,
                    LastMessage = g.First(),
                    UnreadCount = g.Count(m => m.ReceiverUserId == userId && !m.IsRead)
                })
                .ToList();

            return conversations;
        }

        public async Task<List<Message>> GetConversationAsync(string userId, string otherUserId, int propertyId)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Property)
                .Where(m => ((m.SenderUserId == userId && m.ReceiverUserId == otherUserId) || 
                             (m.SenderUserId == otherUserId && m.ReceiverUserId == userId)) && 
                            m.PropertyId == propertyId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(string userId, string otherUserId, int propertyId)
        {
            var unreadMessages = await _context.Messages
                .Where(m => m.ReceiverUserId == userId && m.SenderUserId == otherUserId && m.PropertyId == propertyId && !m.IsRead)
                .ToListAsync();

            foreach (var m in unreadMessages)
            {
                m.IsRead = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.Messages.CountAsync(m => m.ReceiverUserId == userId && !m.IsRead);
        }
    }
}
