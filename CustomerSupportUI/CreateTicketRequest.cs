using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupportUI
{
    public class CreateTicketRequest
    {
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public int CreatedBy { get; set; }
    }
}
