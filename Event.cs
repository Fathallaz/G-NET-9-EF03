using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace G_NET_9_EF03
{
    internal class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
