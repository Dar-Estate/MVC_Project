using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                TotalProperties = await _context.Properties.CountAsync(),
                PendingProperties = await _context.Properties.CountAsync(p => p.Status == PropertyStatus.Pending),
                ApprovedProperties = await _context.Properties.CountAsync(p => p.Status == PropertyStatus.Approved),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalMessages = await _context.Messages.CountAsync(),
                PropertiesForSale = await _context.Properties.CountAsync(p => p.ListingType == ListingType.Sale && p.Status == PropertyStatus.Approved),
                PropertiesForRent = await _context.Properties.CountAsync(p => p.ListingType == ListingType.Rent && p.Status == PropertyStatus.Approved),
                RecentPendingProperties = await _context.Properties
                    .Include(p => p.Agent).Include(p => p.Images)
                    .Where(p => p.Status == PropertyStatus.Pending)
                    .OrderByDescending(p => p.CreatedAt).Take(5).ToListAsync(),
                RecentUsers = await _userManager.Users
                    .OrderByDescending(u => u.CreatedAt).Take(5).ToListAsync()
            };

            var agents = await _userManager.GetUsersInRoleAsync("Agent");
            model.TotalAgents = agents.Count;

            return View(model);
        }

        public async Task<IActionResult> PendingProperties()
        {
            var properties = await _context.Properties
                .Include(p => p.Agent).Include(p => p.Images)
                .Where(p => p.Status == PropertyStatus.Pending)
                .OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(properties);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveProperty(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();
            property.Status = PropertyStatus.Approved;
            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Property approved successfully!";
            return RedirectToAction(nameof(PendingProperties));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectProperty(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();
            property.Status = PropertyStatus.Rejected;
            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Property rejected.";
            return RedirectToAction(nameof(PendingProperties));
        }

        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var user in users)
            {
                userRoles[user.Id] = await _userManager.GetRolesAsync(user);
            }
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BanUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.IsBanned = !user.IsBanned;
            await _userManager.UpdateAsync(user);
            TempData["Success"] = user.IsBanned ? "User banned." : "User unbanned.";
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            await _userManager.DeleteAsync(user);
            TempData["Success"] = "User deleted.";
            return RedirectToAction(nameof(ManageUsers));
        }
    }
}
