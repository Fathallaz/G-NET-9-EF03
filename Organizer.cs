using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF03
{
    internal class Organizer
    {
        public int OrganizerId { get; set; }
        public string Name { get; set; }
        public string? CompanyName { get; set; }
        public bool VerifiedStatus { get; set; }

        public ProfilePage ProfilePage { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}