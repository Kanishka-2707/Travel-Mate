
using System.ComponentModel.DataAnnotations;

namespace Travel_Mate.ViewModels
{
    public class BookingViewModel
    {
        public int HotelId { get; set; }

        [Required]
        [Display(Name = "Guest Name")]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string GuestEmail { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckIn { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOut { get; set; }

        [Range(1, 10)]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; } = 1;
    }
}
