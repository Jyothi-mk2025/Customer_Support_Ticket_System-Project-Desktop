using System.ComponentModel.DataAnnotations;

namespace CustomerSupportAPI.Models
{
    public class TicketComment
    {
        public int CommentId { get; set; }

        public int TicketId { get; set; }

        [Required(ErrorMessage = "Comment cannot be empty")]
        public string CommentText { get; set; }

        public int CommentedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
