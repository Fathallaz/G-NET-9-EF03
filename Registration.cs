using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF03
{
    internal class Registration
    {
        public int RegistrationId { get; set; }
        public string? NoteToOrganizer { get; set; }
        public DateTime RegistrationDateTime { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }
    }
}
