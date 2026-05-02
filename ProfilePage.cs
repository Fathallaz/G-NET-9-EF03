using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF03
{
    internal class ProfilePage
    {
        public int ProfilePageId { get; set; }
        public string Bio { get; set; }
        public string WebsiteLink { get; set; }
        public string Logo { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }
    }
}
