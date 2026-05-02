using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace G_Net_40_EF02.Models
{
    public class Attendee
    {

        public int AttendeeID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // Reference navigation property
        public AttendeeAddress HomeAddress { get; set; }
        public Badge Badge { get; set; }

        // Collection navigation property
        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();
    }
}
