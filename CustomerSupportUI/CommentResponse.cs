using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupportUI
{
    public class CommentResponse
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public string CommentText { get; set; }
        public int CommentedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
