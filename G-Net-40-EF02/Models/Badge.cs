using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using G_Net_40_EF02.Enums;

namespace G_Net_40_EF02.Models
{
    [Table("Badges")]
    public class Badge
    {
        [Key]
        public int BadgeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string BadgeNumber { get; set; }

        [Required]
        public DateTime IssuedDate { get; set; }

        // Ref Enum BadgeTier
        [Required]
        [Column(TypeName = "nvarchar(20)")]
        public BadgeTier Tier { get; set; }

        // Reference navigation property
        public Attendee Attendee { get; set; }

        // Foreign key property
        [ForeignKey("Attendee")]
        public int AttendeeId { get; set; }
    }
}
