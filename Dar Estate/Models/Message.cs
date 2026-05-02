using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dar_Estate.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Sender
        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        [ForeignKey("SenderUserId")]
        public virtual ApplicationUser? Sender { get; set; }

        // Receiver (Agent)
        [Required]
        public string ReceiverUserId { get; set; } = string.Empty;

        [ForeignKey("ReceiverUserId")]
        public virtual ApplicationUser? Receiver { get; set; }

        // Related Property
        public int PropertyId { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property? Property { get; set; }
    }
}
