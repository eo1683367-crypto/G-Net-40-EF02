using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_EF02.Models
{
    public class Registration
    {

        // Reference navigation property
        public Attendee Attendee { get; set; }
        public Event Event { get; set; }

        // Foreign key property
        public int AttendeeId { get; set; }
        public int EventId { get; set; }

        // Extra Attribute
        public string? Note { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}
