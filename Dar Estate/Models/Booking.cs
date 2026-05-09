using Dar_Estate.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dar_Estate.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string BuyerId { get; set; } = string.Empty;

        [ForeignKey("BuyerId")]
        public virtual ApplicationUser? Buyer { get; set; }

        [Required]
        public string SellerId { get; set; } = string.Empty;

        [ForeignKey("SellerId")]
        public virtual ApplicationUser? Seller { get; set; }

        public int PropertyId { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property? Property { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
