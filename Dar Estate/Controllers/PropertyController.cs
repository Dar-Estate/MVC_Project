using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dar_Estate.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IPropertyService _propertyService;
        private readonly INotificationService _notificationService;
        private readonly IEmailSenderService _emailSender;
        private readonly IFavoriteService _favoriteService;
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public PropertyController(
            IPropertyService propertyService,
            INotificationService notificationService,
            IEmailSenderService emailSender,
            IFavoriteService favoriteService,
            IBookingService bookingService,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _propertyService = propertyService;
            _notificationService = notificationService;
            _emailSender = emailSender;
            _favoriteService = favoriteService;
            _bookingService = bookingService;
            _userService = userService;
            _userManager = userManager;
            _environment = environment;
        }

        public async Task<IActionResult> Index(PropertySearchViewModel searchModel)
        {
            var result = await _propertyService.SearchPropertiesAsync(searchModel);
            searchModel.Properties = result.Properties;
            searchModel.TotalCount = result.TotalCount;
            searchModel.AvailableLocations = await _propertyService.GetDistinctLocationsAsync();
            return View(searchModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            if (property.Status != PropertyStatus.Approved)
            {
                var userId = _userManager.GetUserId(User);
                if (!User.IsInRole("Admin") && property.AgentId != userId) return NotFound();
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                ViewBag.IsFavorited = await _favoriteService.IsFavoritedAsync(userId!, id);
                var bookings = await _bookingService.GetBookingsForUserAsync(userId!, false);
                ViewBag.HasPendingBooking = bookings.Any(b => b.PropertyId == id && b.Status == BookingStatus.Pending);
            }

            return View(property);
        }

        [Authorize(Roles = "Agent,Seller")]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Agent,Seller")]
        public async Task<IActionResult> Create(PropertyCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User);
            var property = new Property { Title = model.Title, Description = model.Description, Price = model.Price, Location = model.Location, Address = model.Address, PropertyType = model.PropertyType, ListingType = model.ListingType, Rooms = model.Rooms, Bathrooms = model.Bathrooms, Area = model.Area, AgentId = userId!, Status = PropertyStatus.Pending };

            await _propertyService.CreatePropertyAsync(property, model.Images, _environment.WebRootPath);

            // Notify Admins
            var admins = await _userService.GetUsersInRoleAsync("Admin");
            foreach (var admin in admins)
            {
                await _notificationService.CreateNotificationAsync(
                    admin.Id,
                    "New Property for Review",
                    $"A new property '{model.Title}' has been submitted for review.",
                    Url.Action("PendingProperties", "Admin"),
                    Models.Enums.NotificationType.Property);
            }

            TempData["Success"] = "Property submitted successfully! It will be reviewed by an administrator.";
            return RedirectToAction(nameof(MyProperties));
        }

        [Authorize(Roles = "Agent,Seller,Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && property.AgentId != userId) return Forbid();

            var model = new PropertyEditViewModel { Id = property.Id, Title = property.Title, Description = property.Description, Price = property.Price, Location = property.Location, Address = property.Address, PropertyType = property.PropertyType, ListingType = property.ListingType, Rooms = property.Rooms, Bathrooms = property.Bathrooms, Area = property.Area, ExistingImages = property.Images.ToList() };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Agent,Seller,Admin")]
        public async Task<IActionResult> Edit(int id, PropertyEditViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                var p = await _propertyService.GetPropertyByIdAsync(id);
                model.ExistingImages = p?.Images.ToList() ?? new List<PropertyImage>();
                return View(model);
            }

            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && property.AgentId != userId) return Forbid();

            var updatedProperty = new Property { Id = id, Title = model.Title, Description = model.Description, Price = model.Price, Location = model.Location, Address = model.Address, PropertyType = model.PropertyType, ListingType = model.ListingType, Rooms = model.Rooms, Bathrooms = model.Bathrooms, Area = model.Area };
            await _propertyService.UpdatePropertyAsync(updatedProperty, model.RemoveImageIds, model.NewImages, _environment.WebRootPath);

            TempData["Success"] = "Property updated successfully!";
            return User.IsInRole("Admin") ? RedirectToAction("ManageProperties", "Admin") : RedirectToAction(nameof(MyProperties));
        }

        [Authorize(Roles = "Agent,Seller,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && property.AgentId != userId) return Forbid();

            return View(property);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Agent,Seller,Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && property.AgentId != userId) return Forbid();

            await _propertyService.DeletePropertyAsync(id, _environment.WebRootPath);
            TempData["Success"] = "Property deleted successfully.";
            return User.IsInRole("Admin") ? RedirectToAction("ManageProperties", "Admin") : RedirectToAction(nameof(MyProperties));
        }

        [Authorize(Roles = "Agent,Seller")]
        public async Task<IActionResult> MyProperties()
        {
            var userId = _userManager.GetUserId(User);
            var properties = await _propertyService.GetPropertiesByAgentAsync(userId!);
            return View(properties);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Agent,Seller")]
        public async Task<IActionResult> UpdateStatus(int id, PropertyStatus status)
        {
            var userId = _userManager.GetUserId(User);
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null || property.AgentId != userId) return NotFound();

            await _propertyService.UpdatePropertyStatusAsync(id, status);
            TempData["Success"] = $"Property marked as {status}.";
            return RedirectToAction(nameof(MyProperties));
        }
    }
}
