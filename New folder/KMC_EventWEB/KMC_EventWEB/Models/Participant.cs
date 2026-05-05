using System.ComponentModel.DataAnnotations;

namespace KMC_EventWEB.Models // Namespace 
{
    public class Participant
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an event")]
        [Display(Name = "Event to Join")]
        public int EventId { get; set; } // Foreign key 

        // Registration 
        public virtual Event? Event { get; set; }
    }
}