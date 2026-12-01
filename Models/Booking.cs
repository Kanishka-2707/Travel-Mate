
using System.ComponentModel.DataAnnotations;

namespace Travel_Mate.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string BookingReference { get; set; } = string.Empty;

        public int HotelId { get; set; }
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        public Hotel? Hotel { get; set; }

        [Required]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; } = string.Empty;

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}
