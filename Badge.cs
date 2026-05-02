using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF03
{
    internal class Badge
    {
        public int BadgeId { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; } 

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
