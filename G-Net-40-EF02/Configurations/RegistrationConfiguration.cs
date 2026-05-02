using System;
using System.Collections.Generic;
using System.Text;
using G_Net_40_EF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_40_EF02.Configurations
{
    public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.ToTable("Registrations");

            // Composite Primary Key
            builder.HasKey(r => new { r.EventId, r.AttendeeId });


            // Event 

            builder.HasOne(r => r.Event)
                   .WithMany(e => e.Registrations)
                   .HasForeignKey(r => r.EventId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Attendee

            builder.HasOne(r => r.Attendee)
                 .WithMany(e => e.Registrations)
                 .HasForeignKey(r => r.AttendeeId)
                 .OnDelete(DeleteBehavior.Cascade);

            //----------------------------------------------------------------

            builder.Property(r => r.Note)
                   .IsRequired(false)
                   .HasMaxLength(300);

            builder.Property(r => r.RegistrationDate)
                   .IsRequired();


        }
    }
}
