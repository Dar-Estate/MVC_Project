using Dar_Estate.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dar_Estate.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Address { get; set; }

        [Required]
        public PropertyType PropertyType { get; set; }

        [Required]
        public ListingType ListingType { get; set; }

        [Range(0, 50)]
        public int Rooms { get; set; }

        [Range(0, 20)]
        public int Bathrooms { get; set; }

        [Range(0, 100000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Area { get; set; }

        public PropertyStatus Status { get; set; } = PropertyStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Foreign key
        [Required]
        public string AgentId { get; set; } = string.Empty;

        [ForeignKey("AgentId")]
        public virtual ApplicationUser? Agent { get; set; }

        // Navigation properties
        public virtual ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
