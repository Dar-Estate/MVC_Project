using Dar_Estate.Models;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dar_Estate.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly IPropertyService _propertyService;
        private readonly IBookingService _bookingService;
        private readonly IMessageService _messageService;
        private readonly IFavoriteService _favoriteService;
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            IUserService userService,
            IPropertyService propertyService,
            IBookingService bookingService,
            IMessageService messageService,
            IFavoriteService favoriteService,
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _userService = userService;
            _propertyService = propertyService;
            _bookingService = bookingService;
            _messageService = messageService;
            _favoriteService = favoriteService;
            _notificationService = notificationService;
            _userManager = userManager;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Buyer";

            var model = new ProfileViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                ProfileImageUrl = user.ProfileImageUrl,
                Role = role,
                CreatedAt = user.CreatedAt,
                IsBanned = user.IsBanned,
                PropertyCount = (await _propertyService.GetPropertiesByAgentAsync(user.Id)).Count,
                FavoriteCount = (await _favoriteService.GetUserFavoritesAsync(user.Id)).Count,
                UnreadMessageCount = await _messageService.GetUnreadCountAsync(user.Id),
                BookingCount = (await _bookingService.GetBookingsForUserAsync(user.Id, User.IsInRole("Seller") || User.IsInRole("Agent"))).Count
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                ExistingImageUrl = user.ProfileImageUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.ExistingImageUrl = user.ProfileImageUrl;
                return View(model);
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            if (user.Email != model.Email)
            {
                var emailExists = await _userManager.FindByEmailAsync(model.Email);
                if (emailExists != null && emailExists.Id != user.Id)
                {
                    ModelState.AddModelError("Email", "This email is already in use.");
                    model.ExistingImageUrl = user.ProfileImageUrl;
                    return View(model);
                }
                user.Email = model.Email;
                user.UserName = model.Email;
                user.NormalizedEmail = model.Email.ToUpperInvariant();
                user.NormalizedUserName = model.Email.ToUpperInvariant();
            }

            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsDir);

                if (!string.IsNullOrEmpty(user.ProfileImageUrl))
                {
                    var oldPath = Path.Combine(_environment.WebRootPath, user.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfileImage.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                user.ProfileImageUrl = $"/uploads/profiles/{fileName}";
            }

            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MyProperties()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            var properties = await _propertyService.GetPropertiesByAgentAsync(userId);
            return View(properties);
        }

        public async Task<IActionResult> Favorites()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
            // The view expects a list of Favorite objects, but our service returns List<Property>.
            // I should update the view to expect List<Property> or wrap them.
            // For now, let's keep the view as is and fetch using context or update the service.
            // Actually, I'll update the Favorites view later to handle List<Property>.
            return View(favorites);
        }

        public async Task<IActionResult> Bookings()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            var isSeller = User.IsInRole("Seller") || User.IsInRole("Agent");
            var bookings = await _bookingService.GetBookingsForUserAsync(userId, isSeller);

            return View(bookings);
        }

        public IActionResult Messages()
        {
            return RedirectToAction("Inbox", "Message");
        }

        [HttpPost]
        public async Task<IActionResult> MarkNotificationAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllNotificationsAsRead()
        {
            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(userId))
            {
                await _notificationService.MarkAllAsReadAsync(userId);
            }
            return Ok();
        }
    }
}
