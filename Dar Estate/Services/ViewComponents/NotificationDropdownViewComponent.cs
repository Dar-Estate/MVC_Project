using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dar_Estate.Services.ViewComponents
{
    public class NotificationDropdownViewComponent : ViewComponent
    {
        private readonly INotificationService _notificationService;

        public NotificationDropdownViewComponent(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = ((ClaimsPrincipal)User).FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Content("");
            }

            var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
            return View(notifications);
        }
    }
}
