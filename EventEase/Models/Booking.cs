using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        public Event Event { get; set; }  // navigation (do NOT mark Required)

        [Required, StringLength(120)]
        public string CustomerName { get; set; }

        [EmailAddress, StringLength(200)]
        public string? CustomerEmail { get; set; }

        [Range(1, 100000)]
        public int Attendees { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
