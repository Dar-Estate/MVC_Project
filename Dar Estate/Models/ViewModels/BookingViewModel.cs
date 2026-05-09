using System.ComponentModel.DataAnnotations;

namespace Dar_Estate.Models.ViewModels
{
    public class BookingViewModel
    {
        [Required]
        public int PropertyId { get; set; }

        [Required(ErrorMessage = "Please select a booking date")]
        [DataType(DataType.Date)]
        [Display(Name = "Preferred Date")]
        public DateTime BookingDate { get; set; }
    }
}
