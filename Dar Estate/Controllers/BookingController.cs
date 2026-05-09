using Dar_Estate.Models;
using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dar_Estate.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly INotificationService _notificationService;
        private readonly IEmailSenderService _emailSender;
        private readonly IPropertyService _propertyService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(
            IBookingService bookingService,
            INotificationService notificationService,
            IEmailSenderService emailSender,
            IPropertyService propertyService,
            IUserService userService,
            UserManager<ApplicationUser> userManager)
        {
            _bookingService = bookingService;
            _notificationService = notificationService;
            _emailSender = emailSender;
            _propertyService = propertyService;
            _userService = userService;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please select a valid booking date.";
                return RedirectToAction("Details", "Property", new { id = model.PropertyId });
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var property = await _propertyService.GetPropertyByIdAsync(model.PropertyId);
            if (property == null) return NotFound();

            if (property.AgentId == userId)
            {
                TempData["Error"] = "You cannot book your own property.";
                return RedirectToAction("Details", "Property", new { id = model.PropertyId });
            }

            await _bookingService.CreateBookingAsync(userId, model.PropertyId, model.BookingDate);

            // Notifications
            var buyer = await _userManager.GetUserAsync(User);
            var seller = await _userService.GetUserByIdAsync(property.AgentId);

            if (seller != null)
            {
                await _notificationService.CreateNotificationAsync(
                    seller.Id,
                    "New Booking Request",
                    $"{buyer?.FullName} wants to view '{property.Title}' on {model.BookingDate:MMM dd, yyyy}.",
                    Url.Action("Requests", "Booking"),
                    Models.Enums.NotificationType.Booking);

                await _emailSender.SendEmailAsync(
                    seller.Email!,
                    "New Booking Request - Dar Estate",
                    $"You have a new booking request for your property '{property.Title}' from {buyer?.FullName}. Log in to view details.");
            }

            TempData["Success"] = "Booking request submitted successfully!";
            return RedirectToAction("Details", "Property", new { id = model.PropertyId });
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var bookings = await _bookingService.GetBookingsForUserAsync(userId, false);
            return View(bookings);
        }

        [Authorize(Roles = "Seller,Agent")]
        public async Task<IActionResult> Requests()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var bookings = await _bookingService.GetBookingsForUserAsync(userId, true);
            return View(bookings);
        }

        public async Task<IActionResult> History()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var isSeller = User.IsInRole("Seller") || User.IsInRole("Agent");
            var bookings = await _bookingService.GetBookingsForUserAsync(userId, isSeller);
            return View(bookings);
        }

        [HttpPost]
        [Authorize(Roles = "Seller,Agent,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatus status)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null) return NotFound();

            // Permission check
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && booking.SellerId != userId)
            {
                return Forbid();
            }

            await _bookingService.UpdateBookingStatusAsync(id, status);

            // Notifications to Buyer
            await _notificationService.CreateNotificationAsync(
                booking.BuyerId,
                $"Booking {status}",
                $"Your booking for '{booking.Property?.Title}' has been {status.ToString().ToLower()}.",
                Url.Action("MyBookings", "Booking"),
                Models.Enums.NotificationType.Booking);

            await _emailSender.SendEmailAsync(
                booking.Buyer!.Email!,
                $"Booking {status} - Dar Estate",
                $"Your booking request for '{booking.Property?.Title}' has been {status.ToString().ToLower()}.");

            TempData["Success"] = $"Booking {status} successfully.";
            return RedirectToAction(nameof(Requests));
        }
    }
}
