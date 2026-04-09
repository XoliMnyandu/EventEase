using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventEase.ViewModels
{
    public class EventCreateVM
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; } = DateTime.Today;

        // ✅ nullable int + [Required] works properly for dropdowns
        [Required(ErrorMessage = "Please select a venue.")]
        [Display(Name = "Venue")]
        public int? VenueId { get; set; }

        // dropdown options
        public IEnumerable<SelectListItem> Venues { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
