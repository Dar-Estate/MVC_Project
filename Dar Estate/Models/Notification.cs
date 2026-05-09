using Dar_Estate.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dar_Estate.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Link { get; set; }

        public NotificationType Type { get; set; } = NotificationType.System;

        public NotificationStatus Status { get; set; } = NotificationStatus.Unread;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
