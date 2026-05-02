using System.ComponentModel.DataAnnotations.Schema;

namespace Dar_Estate.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public int PropertyId { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property? Property { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
