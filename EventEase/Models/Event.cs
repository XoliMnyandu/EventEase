using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        // ✅ FK
        public int VenueId { get; set; }

        // ✅ Navigation property must NOT be [Required]
        public Venue Venue { get; set; }
    }
}