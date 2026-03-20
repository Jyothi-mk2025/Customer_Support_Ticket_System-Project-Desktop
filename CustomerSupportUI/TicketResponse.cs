using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupportUI
{
    public class TicketResponse
    {
        public bool success { get; set; }
        public List<Ticket> data { get; set; }
    }
}
