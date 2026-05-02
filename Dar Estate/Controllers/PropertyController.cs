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
    public class PropertyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<PropertyController> _logger;

        public PropertyController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment,
            ILogger<PropertyController> logger)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
            _logger = logger;
        }

        // GET: Property — Public listing with search/filter
        public async Task<IActionResult> Index(PropertySearchViewModel searchModel)
        {
            var query = _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .Where(p => p.Status == PropertyStatus.Approved);

            // Apply search term
            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var term = searchModel.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(term) ||
                    p.Description.ToLower().Contains(term) ||
                    p.Location.ToLower().Contains(term));
            }

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchModel.Location))
                query = query.Where(p => p.Location == searchModel.Location);

            if (searchModel.PropertyType.HasValue)
                query = query.Where(p => p.PropertyType == searchModel.PropertyType.Value);

            if (searchModel.ListingType.HasValue)
                query = query.Where(p => p.ListingType == searchModel.ListingType.Value);

            if (searchModel.MinPrice.HasValue)
                query = query.Where(p => p.Price >= searchModel.MinPrice.Value);

            if (searchModel.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= searchModel.MaxPrice.Value);

            if (searchModel.MinRooms.HasValue)
                query = query.Where(p => p.Rooms >= searchModel.MinRooms.Value);

            if (searchModel.MaxRooms.HasValue)
                query = query.Where(p => p.Rooms <= searchModel.MaxRooms.Value);

            if (searchModel.MinArea.HasValue)
                query = query.Where(p => p.Area >= searchModel.MinArea.Value);

            if (searchModel.MaxArea.HasValue)
                query = query.Where(p => p.Area <= searchModel.MaxArea.Value);

            // Sorting
            query = searchModel.SortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "area_asc" => query.OrderBy(p => p.Area),
                "area_desc" => query.OrderByDescending(p => p.Area),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                "oldest" => query.OrderBy(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            // Pagination
            searchModel.TotalCount = await query.CountAsync();
            searchModel.Properties = await query
                .Skip((searchModel.Page - 1) * searchModel.PageSize)
                .Take(searchModel.PageSize)
                .ToListAsync();

            // Get distinct locations for filter dropdown
            searchModel.AvailableLocations = await _context.Properties
                .Where(p => p.Status == PropertyStatus.Approved)
                .Select(p => p.Location)
                .Distinct()
                .OrderBy(l => l)
                .ToListAsync();

            return View(searchModel);
        }

        // GET: Property/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
                return NotFound();

            // Only show approved properties to non-owners, non-admins
            if (property.Status != PropertyStatus.Approved)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var isAdmin = User.IsInRole("Admin");
                var isOwner = currentUser?.Id == property.AgentId;

                if (!isAdmin && !isOwner)
                    return NotFound();
            }

            // Check if current user has favorited this property
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                ViewBag.IsFavorited = await _context.Favorites
                    .AnyAsync(f => f.UserId == userId && f.PropertyId == id);
            }

            return View(property);
        }

        // GET: Property/Create
        [Authorize(Roles = "Agent")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Property/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Create(PropertyCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var property = new Property
            {
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                Location = model.Location,
                Address = model.Address,
                PropertyType = model.PropertyType,
                ListingType = model.ListingType,
                Rooms = model.Rooms,
                Bathrooms = model.Bathrooms,
                Area = model.Area,
                Status = PropertyStatus.Pending,
                AgentId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            // Handle image uploads
            if (model.Images != null && model.Images.Count > 0)
            {
                await SavePropertyImages(property.Id, model.Images);
            }

            _logger.LogInformation("Property {Id} created by agent {AgentId}.", property.Id, user.Id);
            TempData["Success"] = "Property submitted successfully! It will be reviewed by an administrator.";
            return RedirectToAction(nameof(MyProperties));
        }

        // GET: Property/Edit/5
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);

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

        // POST: Property/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Edit(int id, PropertyEditViewModel model)
        {
            if (id != model.Id) return BadRequest();

            var user = await _userManager.GetUserAsync(User);
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);

            if (property == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.ExistingImages = property.Images.ToList();
                return View(model);
            }

            property.Title = model.Title;
            property.Description = model.Description;
            property.Price = model.Price;
            property.Location = model.Location;
            property.Address = model.Address;
            property.PropertyType = model.PropertyType;
            property.ListingType = model.ListingType;
            property.Rooms = model.Rooms;
            property.Bathrooms = model.Bathrooms;
            property.Area = model.Area;
            property.UpdatedAt = DateTime.UtcNow;

            // Remove selected images
            if (model.RemoveImageIds != null && model.RemoveImageIds.Count > 0)
            {
                var imagesToRemove = property.Images
                    .Where(img => model.RemoveImageIds.Contains(img.Id)).ToList();

                foreach (var img in imagesToRemove)
                {
                    DeleteImageFile(img.ImageUrl);
                    _context.PropertyImages.Remove(img);
                }
            }

            // Add new images
            if (model.NewImages != null && model.NewImages.Count > 0)
            {
                await SavePropertyImages(property.Id, model.NewImages);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Property updated successfully!";
            return RedirectToAction(nameof(MyProperties));
        }

        // GET: Property/Delete/5
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);

            if (property == null) return NotFound();
            return View(property);
        }

        // POST: Property/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);

            if (property == null) return NotFound();

            // Delete image files
            foreach (var img in property.Images)
            {
                DeleteImageFile(img.ImageUrl);
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Property deleted successfully.";
            return RedirectToAction(nameof(MyProperties));
        }

        // GET: Property/MyProperties
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> MyProperties()
        {
            var user = await _userManager.GetUserAsync(User);
            var properties = await _context.Properties
                .Include(p => p.Images)
                .Where(p => p.AgentId == user!.Id)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(properties);
        }

        // POST: Property/UpdateStatus/5  (Agent marks as Sold/Rented)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> UpdateStatus(int id, PropertyStatus status)
        {
            var user = await _userManager.GetUserAsync(User);
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);

            if (property == null) return NotFound();

            if (status == PropertyStatus.Sold || status == PropertyStatus.Rented)
            {
                property.Status = status;
                property.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Property marked as {status}.";
            }

            return RedirectToAction(nameof(MyProperties));
        }

        // Helper: Save uploaded images
        private async Task SavePropertyImages(int propertyId, List<IFormFile> images)
        {
            var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "properties");
            Directory.CreateDirectory(uploadsDir);

            foreach (var image in images)
            {
                if (image.Length > 0 && image.ContentType.StartsWith("image/"))
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadsDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = propertyId,
                        ImageUrl = $"/uploads/properties/{fileName}"
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        // Helper: Delete image file from disk
        private void DeleteImageFile(string imageUrl)
        {
            try
            {
                var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image file: {ImageUrl}", imageUrl);
            }
        }
    }
}
