using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_EF02.Models
{
    public class Event
    {

        public int EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        // Reference navigation property
        public Organizer Organizer { get; set; }
        public Event ParentEvent { get; set; }

        // Foreign key property
        public int OrganizerId { get; set; }
        public int ParentEventId { get; set; }

        // Collection navigation property
        public ICollection<Event> Sessions { get; set; } = new HashSet<Event>();
        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();





    }
}
