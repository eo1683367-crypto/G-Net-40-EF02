using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_EF02.Models
{
    public class ProfilePage
    {
        public int ProfilePageId { get; set; }

        public string? Biography { get; set; }

        public string? WebsiteUrl { get; set; }

        public string? LogoUrl { get; set; }

        // Reference navigation property
        public Organizer Organizer { get; set; }

        // Foreign key property
        public int OrganizerId { get; set; }


    }
}
