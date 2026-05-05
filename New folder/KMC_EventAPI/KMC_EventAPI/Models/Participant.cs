using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KMC_EventAPI.Models
{
    public class Participant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; } // Register wena event eke ID eka

        // Meka dammahama database eke relationship eka hariyata hadenawa
        [ForeignKey("EventId")]
        public Event? Event { get; set; }
    }
}