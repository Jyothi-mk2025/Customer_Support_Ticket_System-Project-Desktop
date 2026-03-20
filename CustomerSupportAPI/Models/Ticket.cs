using System.ComponentModel.DataAnnotations;

namespace CustomerSupportAPI.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        public string TicketNumber { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        public string Priority { get; set; }

        public string Status { get; set; }

        [Required(ErrorMessage = "CreatedBy is required")]
        public int CreatedBy { get; set; }

        public int? AssignedTo { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
