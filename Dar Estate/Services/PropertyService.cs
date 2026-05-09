using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models.ViewModels;
using Dar_Estate.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;

        public PropertyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Property?> GetPropertyByIdAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Agent)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<(List<Property> Properties, int TotalCount)> SearchPropertiesAsync(PropertySearchViewModel searchModel)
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

            int totalCount = await query.CountAsync();
            var properties = await query
                .Skip((searchModel.Page - 1) * searchModel.PageSize)
                .Take(searchModel.PageSize)
                .ToListAsync();

            return (properties, totalCount);
        }

        public async Task CreatePropertyAsync(Property property, List<IFormFile> images, string webRootPath)
        {
            property.CreatedAt = DateTime.UtcNow;
            property.UpdatedAt = DateTime.UtcNow;
            property.Status = PropertyStatus.Pending;

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            if (images != null && images.Count > 0)
            {
                string uploadsFolder = Path.Combine(webRootPath, "uploads", "properties");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                foreach (var image in images)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(image.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(fileStream);
                    }

                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = property.Id,
                        ImageUrl = "/uploads/properties/" + uniqueFileName
                    });
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdatePropertyAsync(Property property, List<int> removeImageIds, List<IFormFile> newImages, string webRootPath)
        {
            var existingProperty = await _context.Properties.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == property.Id);
            if (existingProperty == null) return;

            existingProperty.Title = property.Title;
            existingProperty.Description = property.Description;
            existingProperty.Price = property.Price;
            existingProperty.Location = property.Location;
            existingProperty.Address = property.Address;
            existingProperty.Rooms = property.Rooms;
            existingProperty.Bathrooms = property.Bathrooms;
            existingProperty.Area = property.Area;
            existingProperty.PropertyType = property.PropertyType;
            existingProperty.ListingType = property.ListingType;
            existingProperty.UpdatedAt = DateTime.UtcNow;

            // Remove images
            if (removeImageIds != null && removeImageIds.Count > 0)
            {
                var imagesToRemove = existingProperty.Images.Where(i => removeImageIds.Contains(i.Id)).ToList();
                foreach (var img in imagesToRemove)
                {
                    var fullPath = Path.Combine(webRootPath, img.ImageUrl.TrimStart('/'));
                    if (File.Exists(fullPath)) File.Delete(fullPath);
                    _context.PropertyImages.Remove(img);
                }
            }

            // Add new images
            if (newImages != null && newImages.Count > 0)
            {
                string uploadsFolder = Path.Combine(webRootPath, "uploads", "properties");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                foreach (var image in newImages)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(image.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(fileStream);
                    }

                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = property.Id,
                        ImageUrl = "/uploads/properties/" + uniqueFileName
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeletePropertyAsync(int id, string webRootPath)
        {
            var property = await _context.Properties.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
            if (property != null)
            {
                foreach (var img in property.Images)
                {
                    var fullPath = Path.Combine(webRootPath, img.ImageUrl.TrimStart('/'));
                    if (File.Exists(fullPath)) File.Delete(fullPath);
                }
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdatePropertyStatusAsync(int id, PropertyStatus status)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                property.Status = status;
                property.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Property>> GetPropertiesByAgentAsync(string agentId)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Where(p => p.AgentId == agentId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Property>> GetAllPropertiesAsync()
        {
            return await _context.Properties
                .Include(p => p.Agent)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Property>> GetPendingPropertiesAsync()
        {
            return await _context.Properties
                .Include(p => p.Agent)
                .Include(p => p.Images)
                .Where(p => p.Status == PropertyStatus.Pending)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<string>> GetDistinctLocationsAsync()
        {
            return await _context.Properties
                .Where(p => p.Status == PropertyStatus.Approved)
                .Select(p => p.Location)
                .Distinct()
                .OrderBy(l => l)
                .ToListAsync();
        }
    }
}
