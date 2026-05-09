using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dar_Estate.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IPropertyService _propertyService;
        private readonly IBookingService _bookingService;
        private readonly IMessageService _messageService;
        private readonly INotificationService _notificationService;
        private readonly IEmailSenderService _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public AdminController(
            IUserService userService,
            IPropertyService propertyService,
            IBookingService bookingService,
            IMessageService messageService,
            INotificationService notificationService,
            IEmailSenderService emailSender,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _userService = userService;
            _propertyService = propertyService;
            _bookingService = bookingService;
            _messageService = messageService;
            _notificationService = notificationService;
            _emailSender = emailSender;
            _userManager = userManager;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            var buyersCount = 0;
            var sellersCount = 0;
            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Buyer")) buyersCount++;
                if (await _userManager.IsInRoleAsync(user, "Seller")) sellersCount++;
            }

            var properties = await _propertyService.GetAllPropertiesAsync();
            var bookings = await _bookingService.GetAllBookingsAsync();

            var model = new AdminDashboardViewModel
            {
                TotalProperties = properties.Count,
                PendingProperties = properties.Count(p => p.Status == PropertyStatus.Pending),
                ApprovedProperties = properties.Count(p => p.Status == PropertyStatus.Approved),
                TotalUsers = users.Count,
                TotalBuyers = buyersCount,
                TotalSellers = sellersCount,
                TotalMessages = 0, // Placeholder
                PropertiesForSale = properties.Count(p => p.ListingType == ListingType.Sale && p.Status == PropertyStatus.Approved),
                PropertiesForRent = properties.Count(p => p.ListingType == ListingType.Rent && p.Status == PropertyStatus.Approved),
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == BookingStatus.Pending),
                ConfirmedBookings = bookings.Count(b => b.Status == BookingStatus.Confirmed),
                RecentPendingProperties = properties.Where(p => p.Status == PropertyStatus.Pending).Take(5).ToList(),
                RecentUsers = users.Take(5).ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> PendingProperties()
        {
            var properties = await _propertyService.GetPendingPropertiesAsync();
            return View(properties);
        }

        public async Task<IActionResult> ManageProperties()
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return View(properties);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveProperty(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            await _propertyService.UpdatePropertyStatusAsync(id, PropertyStatus.Approved);

            // Notification
            await _notificationService.CreateNotificationAsync(
                property.AgentId,
                "Property Approved!",
                $"Your property '{property.Title}' has been approved and is now live.",
                Url.Action("Details", "Property", new { id = property.Id }),
                Models.Enums.NotificationType.Property);

            await _emailSender.SendEmailAsync(
                property.Agent!.Email!,
                "Property Approved - Dar Estate",
                $"Congratulations! Your property '{property.Title}' has been approved.");

            TempData["Success"] = "Property approved successfully!";
            return RedirectToAction(nameof(PendingProperties));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectProperty(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            await _propertyService.UpdatePropertyStatusAsync(id, PropertyStatus.Rejected);

            // Notification
            await _notificationService.CreateNotificationAsync(
                property.AgentId,
                "Property Rejected",
                $"Your property '{property.Title}' was not approved. Please review details.",
                null,
                Models.Enums.NotificationType.Property);

            TempData["Success"] = "Property rejected.";
            return RedirectToAction(nameof(PendingProperties));
        }

        [HttpGet]
        public async Task<IActionResult> EditProperty(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            var model = new PropertyEditViewModel
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description,
                Price = property.Price,
                Location = property.Location,
                Address = property.Address,
                PropertyType = property.PropertyType,
                ListingType = property.ListingType,
                Rooms = property.Rooms,
                Bathrooms = property.Bathrooms,
                Area = property.Area,
                ExistingImages = property.Images.ToList()
            };

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProperty(int id, PropertyEditViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                var p = await _propertyService.GetPropertyByIdAsync(id);
                model.ExistingImages = p?.Images.ToList() ?? new List<PropertyImage>();
                return View(model);
            }

            var property = new Property { Id = id, Title = model.Title, Description = model.Description, Price = model.Price, Location = model.Location, Address = model.Address, PropertyType = model.PropertyType, ListingType = model.ListingType, Rooms = model.Rooms, Bathrooms = model.Bathrooms, Area = model.Area };
            await _propertyService.UpdatePropertyAsync(property, model.RemoveImageIds, model.NewImages, _environment.WebRootPath);

            TempData["Success"] = "Property updated successfully!";
            return RedirectToAction(nameof(ManageProperties));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            await _propertyService.DeletePropertyAsync(id, _environment.WebRootPath);
            TempData["Success"] = "Property deleted successfully.";
            return RedirectToAction(nameof(ManageProperties));
        }

        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var user in users)
            {
                userRoles[user.Id] = await _userService.GetUserRolesAsync(user);
            }
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [HttpGet]
        public IActionResult CreateUser() => View(new AdminUserCreateViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(AdminUserCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FullName = model.FullName, PhoneNumber = model.PhoneNumber, EmailConfirmed = true, CreatedAt = DateTime.UtcNow };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);
                TempData["Success"] = $"User '{model.FullName}' created successfully!";
                return RedirectToAction(nameof(ManageUsers));
            }

            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userService.GetUserRolesAsync(user);
            var model = new AdminUserEditViewModel { Id = user.Id, FullName = user.FullName, Email = user.Email!, PhoneNumber = user.PhoneNumber, Role = roles.FirstOrDefault() ?? "Buyer", IsBanned = user.IsBanned };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.IsBanned = model.IsBanned;

            if (user.Email != model.Email)
            {
                user.Email = model.Email;
                user.UserName = model.Email;
            }

            await _userManager.UpdateAsync(user);

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, model.Role);

            TempData["Success"] = "User updated successfully!";
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BanUser(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            if (user.IsBanned) await _userService.UnbanUserAsync(id);
            else await _userService.BanUserAsync(id);
            TempData["Success"] = user.IsBanned ? "User unbanned." : "User banned.";
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _userService.DeleteUserAsync(id);
            TempData["Success"] = "User deleted.";
            return RedirectToAction(nameof(ManageUsers));
        }

        public async Task<IActionResult> ManageBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return View(bookings);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(int id)
        {
            await _bookingService.UpdateBookingStatusAsync(id, BookingStatus.Confirmed);
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking != null)
            {
                await _notificationService.CreateNotificationAsync(booking.BuyerId, "Booking Confirmed", $"Your booking for '{booking.Property?.Title}' is confirmed.", null, Models.Enums.NotificationType.Booking);
            }
            TempData["Success"] = "Booking confirmed!";
            return RedirectToAction(nameof(ManageBookings));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectBooking(int id)
        {
            await _bookingService.UpdateBookingStatusAsync(id, BookingStatus.Rejected);
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking != null)
            {
                await _notificationService.CreateNotificationAsync(booking.BuyerId, "Booking Rejected", $"Your booking for '{booking.Property?.Title}' was rejected.", null, Models.Enums.NotificationType.Booking);
            }
            TempData["Success"] = "Booking rejected.";
            return RedirectToAction(nameof(ManageBookings));
        }

        public async Task<IActionResult> ManageMessages()
        {
            // Simple placeholder as we don't have a full message management service yet
            return View(new List<Message>());
        }
    }
}
