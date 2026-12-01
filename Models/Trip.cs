
namespace Travel_Mate.Models
{
    public class Trip
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Budget { get; set; }

        public bool IsFavorite { get; set; } = false;
    }
}
