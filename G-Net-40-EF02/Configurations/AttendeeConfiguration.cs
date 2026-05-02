using System;
using System.Collections.Generic;
using System.Text;
using G_Net_40_EF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_40_EF02.Configurations
{
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");
            builder.HasKey(a => a.AttendeeID);


            builder.Property(b => b.FullName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(b => b.Email)
                .IsRequired()
                .HasMaxLength(200);

            // Relation With Badge 

            builder.HasOne(r => r.Badge)
                   .WithOne(b => b.Attendee)
                   .HasForeignKey<Badge>(a => a.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Owned Entity
            builder.OwnsOne(a => a.HomeAddress, addr =>
            {
                addr.Property(a => a.Street)
                    .HasMaxLength(200)
                    .IsRequired();

                addr.Property(a => a.City)
                    .HasMaxLength(100)
                    .IsRequired();

                addr.Property(a => a.Country)
                    .HasMaxLength(100)
                    .IsRequired();

                addr.Property(a => a.PostalCode)
                    .HasMaxLength(20)
                    .IsRequired();
            });

        }
    }
}
