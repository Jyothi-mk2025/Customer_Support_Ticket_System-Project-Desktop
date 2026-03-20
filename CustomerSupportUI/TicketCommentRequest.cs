using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupportUI
{
    class TicketCommentRequest
    {
        public int TicketId { get; set; }
        public string CommentText { get; set; }
        public int CommentedBy { get; set; }
    }
}
