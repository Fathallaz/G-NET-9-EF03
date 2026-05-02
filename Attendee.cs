using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace G_NET_9_EF03
{
    internal class Attendee
    {
        public int AttendeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        public Badge Badge { get; set; }
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
