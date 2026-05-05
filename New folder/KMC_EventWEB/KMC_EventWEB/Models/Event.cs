using System.ComponentModel.DataAnnotations;

namespace KMC_EventWEB.Models // WEB එකේදී මෙය KMC_EventWEB.Models ලෙස තිබිය හැක
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string Visibility { get; set; } = "Public";

        [Required]
        public string Type { get; set; } = string.Empty;

        [Required]
        public string CreatedBy { get; set; } = string.Empty;
    }
}