using Dar_Estate.Models;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dar_Estate.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly INotificationService _notificationService;
        private readonly IEmailSenderService _emailSender;
        private readonly IUserService _userService;
        private readonly IPropertyService _propertyService;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessageController(
            IMessageService messageService,
            INotificationService notificationService,
            IEmailSenderService emailSender,
            IUserService userService,
            IPropertyService propertyService,
            UserManager<ApplicationUser> userManager)
        {
            _messageService = messageService;
            _notificationService = notificationService;
            _emailSender = emailSender;
            _userService = userService;
            _propertyService = propertyService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var conversations = await _messageService.GetInboxConversationsAsync(userId);
            ViewBag.Conversations = conversations;
            return View();
        }

        public async Task<IActionResult> Conversation(string receiverId, int propertyId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var otherUser = await _userService.GetUserByIdAsync(receiverId);
            if (otherUser == null) return NotFound();

            var property = await _propertyService.GetPropertyByIdAsync(propertyId);
            if (property == null) return NotFound();

            var messages = await _messageService.GetConversationAsync(userId, receiverId, propertyId);
            await _messageService.MarkAsReadAsync(userId, receiverId, propertyId);

            var model = new ConversationViewModel
            {
                OtherUserId = receiverId,
                OtherUserName = otherUser.FullName,
                OtherUserImage = otherUser.ProfileImageUrl,
                PropertyId = propertyId,
                PropertyTitle = property.Title,
                Messages = messages
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string receiverId, int propertyId, string messageText)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            if (string.IsNullOrWhiteSpace(messageText))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction(nameof(Conversation), new { receiverId, propertyId });
            }

            await _messageService.SendMessageAsync(userId, receiverId, propertyId, messageText.Trim());

            // Notifications
            var sender = await _userManager.GetUserAsync(User);
            var property = await _propertyService.GetPropertyByIdAsync(propertyId);
            var receiver = await _userService.GetUserByIdAsync(receiverId);

            if (receiver != null && property != null)
            {
                await _notificationService.CreateNotificationAsync(
                    receiverId,
                    $"New message from {sender?.FullName}",
                    $"Regarding property: {property.Title}",
                    Url.Action("Conversation", "Message", new { receiverId = userId, propertyId }),
                    Models.Enums.NotificationType.Message);

                await _emailSender.SendEmailAsync(
                    receiver.Email!,
                    $"New Message - Dar Estate",
                    $"You have a new message from {sender?.FullName} regarding '{property.Title}'. Log in to view: {Url.Action("Inbox", "Message", null, Request.Scheme)}");
            }

            return RedirectToAction(nameof(Conversation), new { receiverId, propertyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendFromDetails(string receiverId, int propertyId, string messageText)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            if (string.IsNullOrWhiteSpace(messageText))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction("Details", "Property", new { id = propertyId });
            }

            await _messageService.SendMessageAsync(userId, receiverId, propertyId, messageText.Trim());

            // Notifications
            var sender = await _userManager.GetUserAsync(User);
            var property = await _propertyService.GetPropertyByIdAsync(propertyId);
            var receiver = await _userService.GetUserByIdAsync(receiverId);

            if (receiver != null && property != null)
            {
                await _notificationService.CreateNotificationAsync(
                    receiverId,
                    $"Inquiry for {property.Title}",
                    $"{sender?.FullName} sent you a message.",
                    Url.Action("Conversation", "Message", new { receiverId = userId, propertyId }),
                    Models.Enums.NotificationType.Message);
            }

            TempData["Success"] = "Message sent successfully!";
            return RedirectToAction("Details", "Property", new { id = propertyId });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(string otherUserId, int propertyId)
        {
            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(userId))
            {
                await _messageService.MarkAsReadAsync(userId, otherUserId, propertyId);
            }
            return Ok();
        }
    }
}
