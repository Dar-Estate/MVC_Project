using Dar_Estate.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dar_Estate.Models.ViewModels
{
    public class PropertySearchViewModel
    {
        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Location")]
        public string? Location { get; set; }

        [Display(Name = "Property Type")]
        public PropertyType? PropertyType { get; set; }

        [Display(Name = "Listing Type")]
        public ListingType? ListingType { get; set; }

        [Display(Name = "Min Price")]
        public decimal? MinPrice { get; set; }

        [Display(Name = "Max Price")]
        public decimal? MaxPrice { get; set; }

        [Display(Name = "Min Rooms")]
        public int? MinRooms { get; set; }

        [Display(Name = "Max Rooms")]
        public int? MaxRooms { get; set; }

        [Display(Name = "Min Area (sqm)")]
        public decimal? MinArea { get; set; }

        [Display(Name = "Max Area (sqm)")]
        public decimal? MaxArea { get; set; }

        [Display(Name = "Sort By")]
        public string? SortBy { get; set; }

        // Pagination
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        // Results
        public List<Property> Properties { get; set; } = new();

        // Available locations for dropdown
        public List<string> AvailableLocations { get; set; } = new();
    }
}
