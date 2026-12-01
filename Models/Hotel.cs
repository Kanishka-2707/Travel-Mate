
using System.ComponentModel.DataAnnotations;

namespace Travel_Mate.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public decimal Rating { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string Amenities { get; set; } = string.Empty;

        public int AvailableRooms { get; set; }
    }
}
