using System.ComponentModel.DataAnnotations;

namespace KMC_EventAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string PasswordHash { get; set; } = default!;

        [Required]
        public string Role { get; set; } = default!; // "Admin" or "Staff"
    }
}