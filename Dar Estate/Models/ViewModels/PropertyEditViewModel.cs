using Dar_Estate.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dar_Estate.Models.ViewModels
{
    public class PropertyEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        [Display(Name = "Property Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100)]
        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Full Address")]
        public string? Address { get; set; }

        [Required]
        [Display(Name = "Property Type")]
        public PropertyType PropertyType { get; set; }

        [Required]
        [Display(Name = "Listing Type")]
        public ListingType ListingType { get; set; }

        [Range(0, 50)]
        [Display(Name = "Rooms")]
        public int Rooms { get; set; }

        [Range(0, 20)]
        [Display(Name = "Bathrooms")]
        public int Bathrooms { get; set; }

        [Range(0, 100000)]
        [Display(Name = "Area (sqm)")]
        public decimal Area { get; set; }

        [Display(Name = "New Images")]
        public List<IFormFile>? NewImages { get; set; }

        // Existing images for display
        public List<PropertyImage> ExistingImages { get; set; } = new();

        // IDs of images to remove
        public List<int>? RemoveImageIds { get; set; }
    }
}
