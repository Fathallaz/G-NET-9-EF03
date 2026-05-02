using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF03
{
    internal class Session
    {
        public int SessionId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        public int ParentEventId { get; set; }
        public Event ParentEvent { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
