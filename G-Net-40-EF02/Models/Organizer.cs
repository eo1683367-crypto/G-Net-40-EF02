using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_EF02.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }

        public string Name { get; set; }

        public string? CompanyName { get; set; }

        public bool IsVerifiedStatus { get; set; }

        // Reference navigation property
        public ProfilePage? ProfilePage { get; set; }

        // Collection navigation property
        public ICollection<Event> Events { get; set; } = new HashSet<Event>();

    }
}
