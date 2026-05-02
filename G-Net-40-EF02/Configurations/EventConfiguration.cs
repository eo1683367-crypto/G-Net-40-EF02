using System;
using System.Collections.Generic;
using System.Text;
using G_Net_40_EF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_40_EF02.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");
            builder.HasKey(e => e.EventId);

            builder.Property(e => e.Title)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(e => e.Description)
                   .IsRequired()
                   .HasMaxLength(300);

            builder.Property(e => e.StartDate)
                   .IsRequired()
                   .HasDefaultValueSql("GetDate()");

            builder.Property(e => e.EndDate)
                   .IsRequired(false);

            builder.Property(e => e.MaxAttendees)
                   .IsRequired();

            // Relationship with Organizer

            builder.HasOne(e => e.Organizer)
                   .WithMany(o => o.Events)
                   .HasForeignKey(e => e.OrganizerId)
                   .OnDelete(DeleteBehavior.NoAction);

            // Self-Referencing (Sessions)

            builder.HasMany(e => e.Sessions)
                   .WithOne(s => s.ParentEvent)
                   .HasForeignKey(e => e.ParentEventId)
                   .OnDelete(DeleteBehavior.NoAction);

            // Shadow Properties
            builder.Property<DateTime>("CreatedAt")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property<DateTime>("UpdatedAt")
                   .HasDefaultValueSql("GETDATE()");


        }
    }
}
