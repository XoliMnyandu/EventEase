using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventEase.ViewModels
{
    public class BookingCreateVM
    {
        [Required(ErrorMessage = "Please select an event.")]
        [Display(Name = "Event")]
        public int? EventId { get; set; } // nullable = Required works correctly

        [Required, StringLength(120)]
        [Display(Name = "Customer name")]
        public string CustomerName { get; set; }

        [EmailAddress, StringLength(200)]
        [Display(Name = "Customer email")]
        public string? CustomerEmail { get; set; }

        [Range(1, 100000, ErrorMessage = "Attendees must be at least 1.")]
        public int Attendees { get; set; } = 1;

        public IEnumerable<SelectListItem> EventList { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}